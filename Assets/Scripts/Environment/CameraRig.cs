using UnityEngine;

// Owns the main camera's pose: eases between the normal view and a raised combat view,
// and layers screen shake on top so shakes never fight with camera moves.
public class CameraRig : MonoBehaviour
{
    public static CameraRig Instance;

    [Header("Combat View")]
    public Vector3 combatPosition = new Vector3(0f, 3.1f, -4.9f);
    public Vector3 combatLookOffset = new Vector3(0f, 0.15f, 0.6f);
    public float laneShift = 0.45f;
    public float moveSharpness = 4f;

    private Vector3 homePosition;
    private Quaternion homeRotation;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private Vector3 currentPosition;
    private Quaternion currentRotation;

    private float shakeTimeLeft;
    private float shakeDuration;
    private float shakeMagnitude;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        homePosition = transform.position;
        homeRotation = transform.rotation;
        targetPosition = currentPosition = homePosition;
        targetRotation = currentRotation = homeRotation;
    }

    Vector3 BoardCenter => BoardManager.Instance != null ? BoardManager.Instance.transform.position : Vector3.zero;

    public void FocusCombat() => FocusLane(-1);

    // lane -1 frames the whole board; 0..2 leans toward that column.
    public void FocusLane(int lane)
    {
        Vector3 shift = lane < 0 ? Vector3.zero : Vector3.right * (lane - 1) * laneShift;
        targetPosition = BoardCenter + combatPosition + shift;
        Vector3 lookAt = BoardCenter + combatLookOffset + shift * 0.6f;
        targetRotation = Quaternion.LookRotation(lookAt - targetPosition);
    }

    // Stay in the seat but turn to look at a point (used to watch the Earth explode through the window).
    public void LookAtPoint(Vector3 point)
    {
        targetPosition = homePosition;
        targetRotation = Quaternion.LookRotation(point - homePosition);
    }

    public void ReturnHome()
    {
        targetPosition = homePosition;
        targetRotation = homeRotation;
    }

    public void Shake(float duration, float magnitude)
    {
        // Keep the stronger of overlapping shakes.
        if (shakeTimeLeft > 0f && magnitude * duration < shakeMagnitude * shakeTimeLeft) return;
        shakeDuration = shakeTimeLeft = duration;
        shakeMagnitude = magnitude;
    }

    void LateUpdate()
    {
        float blend = 1f - Mathf.Exp(-moveSharpness * Time.unscaledDeltaTime);
        currentPosition = Vector3.Lerp(currentPosition, targetPosition, blend);
        currentRotation = Quaternion.Slerp(currentRotation, targetRotation, blend);

        Vector3 shake = Vector3.zero;
        if (shakeTimeLeft > 0f)
        {
            shakeTimeLeft -= Time.unscaledDeltaTime;
            float strength = shakeMagnitude * Mathf.Clamp01(shakeTimeLeft / shakeDuration);
            shake = (transform.right * Random.Range(-1f, 1f) + transform.up * Random.Range(-1f, 1f)) * strength;
        }

        transform.SetPositionAndRotation(currentPosition + shake, currentRotation);
    }
}
