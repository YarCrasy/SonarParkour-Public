using UnityEngine;

public class PenduleObstacle : MonoBehaviour
{
    [SerializeField] Vector3 rotationAxis = Vector3.forward;
    [SerializeField, Min(0f)] float maxAngle = 35f;
    [SerializeField, Min(0f)] float frequency = 1f;
    [SerializeField] float phaseOffset;

    [Header("Player Push")]
    [SerializeField, Min(0f)] float contactPushPerSecond = 40f;
    [SerializeField, Min(0f)] float upwardPushPerSecond = 8f;
    [SerializeField, Min(0f)] float impactPush = 4f;

    Quaternion initialLocalRotation;

    void Awake()
    {
        initialLocalRotation = transform.localRotation;
    }

    void Update()
    {
        if (rotationAxis.sqrMagnitude <= 0f)
            return;

        float angle = Mathf.Sin((Time.time * frequency * Mathf.PI * 2f) + phaseOffset) * maxAngle;
        Quaternion swing = Quaternion.AngleAxis(angle, rotationAxis.normalized);
        transform.localRotation = initialLocalRotation * swing;
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody playerRigidbody = collision.rigidbody;
        if (!IsPlayerRigidbody(playerRigidbody))
            return;

        ApplyImpactPush(playerRigidbody, GetPushDirection(collision, playerRigidbody));
    }

    void OnCollisionStay(Collision collision)
    {
        Rigidbody playerRigidbody = collision.rigidbody;
        if (!IsPlayerRigidbody(playerRigidbody))
            return;

        ApplyContactPush(playerRigidbody, GetPushDirection(collision, playerRigidbody));
    }

    void OnTriggerEnter(Collider other)
    {
        if (!TryGetPlayerRigidbody(other, out Rigidbody playerRigidbody))
            return;

        ApplyImpactPush(playerRigidbody, GetPushDirection(other));
    }

    void OnTriggerStay(Collider other)
    {
        if (!TryGetPlayerRigidbody(other, out Rigidbody playerRigidbody))
            return;

        ApplyContactPush(playerRigidbody, GetPushDirection(other));
    }

    void ApplyImpactPush(Rigidbody target, Vector3 rawDirection)
    {
        if (!IsPlayerRigidbody(target) || impactPush <= 0f)
            return;

        Vector3 pushDirection = GetPlanarPushDirection(rawDirection);
        Vector3 velocityChange = pushDirection * impactPush;
        velocityChange += Vector3.up * (upwardPushPerSecond * Time.fixedDeltaTime);
        target.AddForce(velocityChange, ForceMode.VelocityChange);
    }

    void ApplyContactPush(Rigidbody target, Vector3 rawDirection)
    {
        if (!IsPlayerRigidbody(target) || (contactPushPerSecond <= 0f && upwardPushPerSecond <= 0f))
            return;

        Vector3 pushDirection = GetPlanarPushDirection(rawDirection);
        Vector3 velocityChange = (pushDirection * contactPushPerSecond) + (Vector3.up * upwardPushPerSecond);
        target.AddForce(velocityChange * Time.fixedDeltaTime, ForceMode.VelocityChange);
    }

    Vector3 GetPushDirection(Collision collision, Rigidbody playerRigidbody)
    {
        if (collision.contactCount > 0)
        {
            ContactPoint contact = collision.GetContact(0);
            return playerRigidbody.worldCenterOfMass - contact.point;
        }

        return playerRigidbody.worldCenterOfMass - transform.position;
    }

    Vector3 GetPushDirection(Collider other)
    {
        Vector3 closestPoint = other.ClosestPoint(transform.position);
        return other.attachedRigidbody.worldCenterOfMass - closestPoint;
    }

    Vector3 GetPlanarPushDirection(Vector3 rawDirection)
    {
        Vector3 planar = Vector3.ProjectOnPlane(rawDirection, Vector3.up);
        if (planar.sqrMagnitude <= 0.0001f)
            planar = Vector3.ProjectOnPlane(transform.forward, Vector3.up);

        return planar.sqrMagnitude > 0.0001f ? planar.normalized : Vector3.forward;
    }

    bool TryGetPlayerRigidbody(Collider other, out Rigidbody playerRigidbody)
    {
        playerRigidbody = other.attachedRigidbody;
        return IsPlayerRigidbody(playerRigidbody);
    }

    bool IsPlayerRigidbody(Rigidbody target)
    {
        if (target == null)
            return false;

        return target.GetComponent<PlayerMovement>() != null;
    }
}
