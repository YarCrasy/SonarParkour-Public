using UnityEngine;

public class PlayerView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] InputIndex inputIndex;
    [SerializeField] Transform cameraPivot;

    [Header("Settings")]
    [SerializeField] float lookSensitivity = 0.12f;
    [SerializeField] float minPitch = -80f;
    [SerializeField] float maxPitch = 80f;
    [SerializeField] bool lockCursor = true;

    float pitch;

    void Start()
    {
        if (cameraPivot == null && Camera.main != null)
            cameraPivot = Camera.main.transform;

        if (cameraPivot != null)
            pitch = cameraPivot.localEulerAngles.x;

        if (pitch > 180f)
            pitch -= 360f;

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        if (inputIndex == null || cameraPivot == null)
            return;

        Vector2 lookInput = inputIndex.GetPlayerLook();
        float yawDelta = lookInput.x * lookSensitivity;
        float pitchDelta = lookInput.y * lookSensitivity;

        transform.Rotate(0f, yawDelta, 0f);

        pitch -= pitchDelta;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
