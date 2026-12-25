using UnityEngine;

public class AxeWave : MonoBehaviour
{
    [SerializeField] private float maxAngle = 35f; // Degrees left/right from center
    [SerializeField] private float speed = 2f;
    [SerializeField] private Vector3 rotationAxis = Vector3.forward; // Z in 2D, X/Z in 3D

    private Quaternion startRotation;

    private void Awake()
    {
        startRotation = transform.localRotation;
    }

    private void Update()
    {
        float angle = Mathf.Sin(Time.time * speed) * maxAngle;
        transform.localRotation = startRotation * Quaternion.AngleAxis(angle, rotationAxis);
    }
}
