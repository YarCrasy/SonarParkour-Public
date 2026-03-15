using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(AudioSource))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] InputIndex inputIndex;
    [SerializeField] Rigidbody playerRigidbody;
    [SerializeField] CapsuleCollider capsuleCollider;
    [SerializeField] AudioSource footstepSource;

    [Header("Movement")]
    [SerializeField] float speed = 5f;
    [SerializeField] float sprintSpeed = 8f;
    [SerializeField] float groundAcceleration = 30f;
    [SerializeField] float airAcceleration = 12f;
    [SerializeField] float maxHorizontalSpeed = 8.5f;
    [SerializeField] float maxUpwardSpeed = 10f;
    [SerializeField] float maxDownwardSpeed = 20f;

    [Header("Jump")]
    [SerializeField] float jumpForce = 5.5f;
    [SerializeField] float groundCheckDistance = 0.15f;
    [SerializeField, Range(0f, 89f)] float maxGroundSlope = 60f;
    [SerializeField] LayerMask groundMask = ~0;

    [Header("Anti-Friction")]
    [SerializeField] PhysicsMaterial antiFrictionMaterial;
    [SerializeField] bool createRuntimeAntiFrictionMaterial = true;

    [Header("Footsteps")]
    [SerializeField] AudioClip[] footstepClips;
    [SerializeField] float minStepInterval = 0.33f;
    [SerializeField] float maxStepInterval = 0.5f;
    [SerializeField] float movementThreshold = 0.1f;
    [SerializeField] float footstepVolume = 0.4f;
    [SerializeField] Vector2 footstepPitchRange = new(0.95f, 1.05f);

    float stepTimer;
    int lastFootstepIndex = -1;
    Vector2 moveInput;
    bool sprintHeld;
    bool jumpQueued;
    bool isGrounded;

    void Start()
    {
        CacheReferences();
        ConfigureCapsuleFriction();
        ConfigureFootstepSource();
        LoadFootstepClipsIfNeeded();
        ResetStepTimer();
    }

    void Update()
    {
        if (inputIndex == null)
            return;

        ReadInput();
        QueueJumpInput();
        TickFootsteps();
    }

    void FixedUpdate()
    {
        if (playerRigidbody == null || capsuleCollider == null)
            return;

        UpdateGroundedState();
        ApplyHorizontalMovement();
        ConsumeJump();
    }

    void CacheReferences()
    {
        if (playerRigidbody == null) playerRigidbody = GetComponent<Rigidbody>();
        if (capsuleCollider == null) capsuleCollider = GetComponent<CapsuleCollider>();
        if (footstepSource == null) footstepSource = GetComponent<AudioSource>();
        if (footstepSource == null) footstepSource = gameObject.AddComponent<AudioSource>();
    }

    void ConfigureCapsuleFriction()
    {
        if (capsuleCollider == null)
            return;

        if (antiFrictionMaterial == null && createRuntimeAntiFrictionMaterial)
            antiFrictionMaterial = CreateRuntimeAntiFrictionMaterial();

        if (antiFrictionMaterial != null)
            capsuleCollider.sharedMaterial = antiFrictionMaterial;
    }

    PhysicsMaterial CreateRuntimeAntiFrictionMaterial()
    {
        PhysicsMaterial material = new("PlayerAntiFriction")
        {
            dynamicFriction = 0f,
            staticFriction = 0f,
            bounciness = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounceCombine = PhysicsMaterialCombine.Minimum
        };
        return material;
    }
    
    void ConfigureFootstepSource()
    {
        if (footstepSource == null)
            return;

        footstepSource.playOnAwake = false;
        footstepSource.loop = false;
        footstepSource.spatialBlend = 0f;
    }

    void LoadFootstepClipsIfNeeded()
    {
        if (footstepClips != null && footstepClips.Length > 0)
            return;

        footstepClips = Resources.LoadAll<AudioClip>("Audio/Footsteps/Clips");
    }

    void ReadInput()
    {
        moveInput = inputIndex.GetPlayerMove();
        sprintHeld = inputIndex.GetPlayerSprint();
    }

    void QueueJumpInput()
    {
        if (inputIndex.GetPlayerJump())
            jumpQueued = true;
    }

    void ConsumeJump()
    {
        if (jumpQueued && isGrounded)
            Jump();

        jumpQueued = false;
    }

    void TickFootsteps()
    {
        if (!CanProcessFootsteps())
            return;

        if (moveInput.magnitude <= movementThreshold)
        {
            stepTimer = 0f;
            return;
        }

        float speedFactor = GetHorizontalSpeedFactor();
        stepTimer -= Time.deltaTime * Mathf.Lerp(0.6f, 1.7f, speedFactor);
        if (stepTimer > 0f)
            return;

        PlayRandomFootstep();
    }

    bool CanProcessFootsteps()
    {
        if (footstepSource == null || footstepClips == null || footstepClips.Length == 0)
            return false;

        if (playerRigidbody == null)
            return false;

        if (isGrounded)
            return true;

        stepTimer = 0f;
        return false;
    }

    float GetHorizontalSpeedFactor()
    {
        Vector3 velocity = playerRigidbody.linearVelocity;
        float velocityMagnitude = new Vector3(velocity.x, 0f, velocity.z).magnitude;
        float maxSpeed = Mathf.Max(speed, sprintSpeed, 0.01f);
        return Mathf.InverseLerp(0.05f, maxSpeed, velocityMagnitude);
    }

    void PlayRandomFootstep()
    {
        int index = GetRandomFootstepIndex();
        lastFootstepIndex = index;

        AudioClip clip = footstepClips[index];
        if (clip == null)
            return;

        footstepSource.pitch = Random.Range(footstepPitchRange.x, footstepPitchRange.y);
        footstepSource.PlayOneShot(clip, footstepVolume);
        ResetStepTimer();
    }

    int GetRandomFootstepIndex()
    {
        int index = Random.Range(0, footstepClips.Length);
        if (footstepClips.Length > 1 && index == lastFootstepIndex)
            index = (index + 1) % footstepClips.Length;

        return index;
    }

    void ResetStepTimer()
    {
        float min = Mathf.Max(0.05f, minStepInterval);
        float max = Mathf.Max(min, maxStepInterval);
        stepTimer = Random.Range(min, max);
    }

    void ApplyHorizontalMovement()
    {
        Vector3 desired = GetDesiredMovementDirection();
        float targetSpeed = sprintHeld ? sprintSpeed : speed;
        Vector3 targetHorizontalVelocity = desired * targetSpeed;
        Vector3 currentVelocity = playerRigidbody.linearVelocity;
        Vector3 currentHorizontal = GetHorizontalVelocity(currentVelocity);

        float accel = isGrounded ? groundAcceleration : airAcceleration;
        Vector3 nextHorizontal = Vector3.MoveTowards(currentHorizontal, targetHorizontalVelocity, accel * Time.fixedDeltaTime);
        Vector3 nextVelocity = new(nextHorizontal.x, currentVelocity.y, nextHorizontal.z);
        nextVelocity = ClampVelocity(nextVelocity);
        playerRigidbody.linearVelocity = nextVelocity;
    }

    Vector3 ClampVelocity(Vector3 velocity)
    {
        Vector3 horizontal = new(velocity.x, 0f, velocity.z);
        if (maxHorizontalSpeed > 0f)
        {
            float maxHorizontalSpeedSqr = maxHorizontalSpeed * maxHorizontalSpeed;
            if (horizontal.sqrMagnitude > maxHorizontalSpeedSqr)
                horizontal = horizontal.normalized * maxHorizontalSpeed;
        }

        float vertical = velocity.y;
        if (maxUpwardSpeed > 0f && vertical > maxUpwardSpeed)
            vertical = maxUpwardSpeed;

        float maxFallSpeed = Mathf.Abs(maxDownwardSpeed);
        if (maxFallSpeed > 0f && vertical < -maxFallSpeed)
            vertical = -maxFallSpeed;

        return new Vector3(horizontal.x, vertical, horizontal.z);
    }

    Vector3 GetDesiredMovementDirection()
    {
        Vector3 desired = (transform.right * moveInput.x) + (transform.forward * moveInput.y);
        desired.y = 0f;
        if (desired.sqrMagnitude > 1f)
            desired.Normalize();

        return desired;
    }

    Vector3 GetHorizontalVelocity(Vector3 velocity)
    {
        return new Vector3(velocity.x, 0f, velocity.z);
    }

    void Jump()
    {
        Vector3 velocity = playerRigidbody.linearVelocity;
        velocity.y = 0f;
        playerRigidbody.linearVelocity = velocity;
        playerRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        isGrounded = false;
    }

    void UpdateGroundedState()
    {
        float radius = GetScaledCapsuleRadius() * 0.9f;
        Vector3 castOrigin = GetLowerCapsuleSphereCenterWorld(radius) + (Vector3.up * 0.02f);
        float castDistance = groundCheckDistance + 0.02f;

        bool hitGround = Physics.SphereCast(
            castOrigin,
            radius,
            Vector3.down,
            out RaycastHit hit,
            castDistance,
            groundMask,
            QueryTriggerInteraction.Ignore);

        isGrounded = hitGround && Vector3.Angle(hit.normal, Vector3.up) <= maxGroundSlope;
    }

    Vector3 GetCapsuleCenterWorld()
    {
        return transform.TransformPoint(capsuleCollider.center);
    }

    Vector3 GetLowerCapsuleSphereCenterWorld(float radius)
    {
        Vector3 center = GetCapsuleCenterWorld();
        float halfHeight = GetScaledCapsuleHalfHeight();
        float sphereCenterOffset = Mathf.Max(halfHeight - radius, 0f);
        return center - (Vector3.up * sphereCenterOffset);
    }

    Vector3 GetFeetWorldPosition()
    {
        Vector3 center = GetCapsuleCenterWorld();
        float halfHeight = GetScaledCapsuleHalfHeight();
        return center - (Vector3.up * halfHeight);
    }

    float GetScaledCapsuleRadius()
    {
        float scaleX = Mathf.Abs(transform.lossyScale.x);
        float scaleZ = Mathf.Abs(transform.lossyScale.z);
        float maxHorizontalScale = Mathf.Max(scaleX, scaleZ);
        return capsuleCollider.radius * maxHorizontalScale;
    }

    float GetScaledCapsuleHalfHeight()
    {
        float scaleY = Mathf.Abs(transform.lossyScale.y);
        return capsuleCollider.height * scaleY * 0.5f;
    }
}
