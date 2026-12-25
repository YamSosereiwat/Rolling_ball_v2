using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody))]
public class MoveLeftRight : MonoBehaviour
{
    private enum ZDirection
    {
        Positive,
        Negative
    }

    [SerializeField] private float distance = 3f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private ZDirection direction = ZDirection.Positive;

    private Rigidbody body;
    private Vector3 startPosition;

    public Vector3 Velocity { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        startPosition = transform.position;
    }

    private void FixedUpdate()
    {
        float offset = Mathf.PingPong(Time.fixedTime * speed + distance, distance * 2f) - distance;
        float directionSign = direction == ZDirection.Positive ? 1f : -1f;
        Vector3 targetPosition = startPosition + new Vector3(0f, 0f, offset * directionSign);
        Velocity = (targetPosition - body.position) / Time.fixedDeltaTime;
        body.MovePosition(targetPosition);
    }
}
