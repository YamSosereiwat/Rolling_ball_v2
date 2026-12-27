using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float moveSpeed = 7f;
    [SerializeField, Min(0f)] private float boostSpeed = 11f;
    [SerializeField, Min(0f)] private float acceleration = 18f;
    [SerializeField, Min(0f)] private float deceleration = 12f;
    [SerializeField, Min(0f)] private float airControl = 0.3f;
    [SerializeField, Min(0f)] private float rollTorque = 8f;
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private bool useGravity = true;
    [SerializeField] private Transform visualRoot;
    [SerializeField, Min(0f)] private float visualFacingSpeed = 12f;
    [SerializeField, Min(0f)] private float turnSpeed = 120f;

    [Header("Jump and ground detection")]
    [SerializeField, Min(0f)] private float jumpForce = 6f;
    [SerializeField, Min(0f)] private float groundCheckDistance = 0.08f;
    [SerializeField, Range(0f, 89f)] private float maximumGroundAngle = 55f;

    private Rigidbody body;
    private SphereCollider sphereCollider;
    private Renderer[] visualRenderers;
    private bool[] visualRendererStates;
    private bool sphereColliderWasEnabled;
    private bool bodyWasKinematic;
    private bool isDeathHidden;
    private Vector2 moveInput;
    private bool boostHeld;
    private bool jumpRequested;
    private bool isGrounded;
    private Vector3 groundNormal = Vector3.up;
    private Vector3 groundVelocity;
    private float visualYaw;
    private bool hasVisualYaw;
    private float facingYaw;

    public float FacingYaw => facingYaw;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        sphereCollider = GetComponent<SphereCollider>();
        bodyWasKinematic = body.isKinematic;
        sphereColliderWasEnabled = sphereCollider.enabled;
        visualRenderers = GetComponentsInChildren<Renderer>(true);
        visualRendererStates = new bool[visualRenderers.Length];
        for (int i = 0; i < visualRenderers.Length; i++)
        {
            visualRendererStates[i] = visualRenderers[i].enabled;
        }

        if (visualRoot == null)
        {
            visualRoot = FindVisualRoot(transform);
        }
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.maxAngularVelocity = 20f;
        body.useGravity = useGravity;
        facingYaw = transform.eulerAngles.y;
        if (visualRoot != null)
        {
            visualYaw = visualRoot.eulerAngles.y;
            hasVisualYaw = true;
        }
    }

    private static Transform FindVisualRoot(Transform root)
    {
        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);
            string name = child.name;
            if (name.IndexOf("Visual", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("Model", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("Mesh", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return child;
            }
        }

        return null;
    }

    private void LateUpdate()
    {
        if (visualRoot == null)
        {
            return;
        }

        if (!hasVisualYaw)
        {
            visualYaw = facingYaw;
            hasVisualYaw = true;
        }
        else
        {
            visualYaw = Mathf.MoveTowardsAngle(
                visualYaw,
                facingYaw,
                visualFacingSpeed * Time.deltaTime);
        }

        visualRoot.rotation = Quaternion.Euler(0f, visualYaw, visualRoot.eulerAngles.z);
    }

    private void Update()
    {
        if (!CanReceiveInput())
        {
            moveInput = Vector2.zero;
            boostHeld = false;
            jumpRequested = false;
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            moveInput = Vector2.zero;
            boostHeld = false;
            jumpRequested = false;
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;
        horizontal += keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? -1f : 0f;
        horizontal += keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f;
        vertical += keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? -1f : 0f;
        vertical += keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f;

        moveInput = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        boostHeld = keyboard.leftShiftKey.isPressed;
        jumpRequested = keyboard.spaceKey.wasPressedThisFrame;

        if (moveInput.sqrMagnitude > 0f || boostHeld || jumpRequested)
        {
            if (GameManager.Instance == null)
            {
                GameManager.CreateInstance();
            }

            GameManager.Instance?.StartTimer();
        }
    }

    private void FixedUpdate()
    {
        if (isDeathHidden)
        {
            jumpRequested = false;
            return;
        }

        UpdateGroundedState();
        Move();

        if (jumpRequested && isGrounded && CanReceiveInput())
        {
            body.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        jumpRequested = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (HazardVolume.IsHazard(collision.collider))
        {
            HazardVolume.KillPlayer(collision.collider);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (HazardVolume.IsHazard(other))
        {
            HazardVolume.KillPlayer(other);
        }
    }

    private void UpdateGroundedState()
    {
        Vector3 worldCenter = sphereCollider.transform.TransformPoint(sphereCollider.center);
        Vector3 scale = sphereCollider.transform.lossyScale;
        float radius = sphereCollider.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
        Vector3 origin = worldCenter + Vector3.up * (radius + 0.02f);
        float probeRadius = radius * 0.9f;
        float probeDistance = radius * 1.1f + groundCheckDistance;

        if (Physics.SphereCast(
                origin,
                probeRadius,
                Vector3.down,
                out RaycastHit hit,
                probeDistance,
                groundMask,
                QueryTriggerInteraction.Ignore) &&
            Vector3.Angle(hit.normal, Vector3.up) <= maximumGroundAngle)
        {
            isGrounded = true;
            groundNormal = hit.normal;
            MoveLeftRight movingPlatform = hit.rigidbody != null
                ? hit.rigidbody.GetComponent<MoveLeftRight>()
                : null;
            groundVelocity = movingPlatform != null ? movingPlatform.Velocity : Vector3.zero;
        }
        else
        {
            isGrounded = false;
            groundNormal = Vector3.up;
            groundVelocity = Vector3.zero;
        }
    }

    private void Move()
    {
        facingYaw = Mathf.Repeat(facingYaw + moveInput.x * turnSpeed * Time.fixedDeltaTime, 360f);
        Quaternion facingRotation = Quaternion.Euler(0f, facingYaw, 0f);
        Vector3 forward = facingRotation * Vector3.forward;
        Vector3 moveDirection = forward * moveInput.y;

        Vector3 movementNormal = isGrounded ? groundNormal : Vector3.up;
        if (isGrounded && moveDirection.sqrMagnitude > 0f)
        {
            moveDirection = Vector3.ProjectOnPlane(moveDirection, groundNormal).normalized;
        }

        float maximumSpeed = boostHeld && moveInput.y != 0f ? boostSpeed : moveSpeed;
        Vector3 currentPlanarVelocity = Vector3.ProjectOnPlane(body.linearVelocity, movementNormal);
        Vector3 targetVelocity = groundVelocity + forward * (maximumSpeed * moveInput.y);
        float response = Mathf.Abs(moveInput.y) > 0f ? acceleration : deceleration;
        if (!isGrounded)
        {
            response *= airControl;
        }

        Vector3 accelerationToApply = Vector3.ClampMagnitude(
            (targetVelocity - currentPlanarVelocity) * response,
            response);
        body.AddForce(accelerationToApply, ForceMode.Acceleration);

        if (moveDirection.sqrMagnitude > 0f)
        {
            Vector3 torqueAxis = Vector3.Cross(Vector3.up, moveDirection);
            float torqueScale = isGrounded ? 1f : airControl;
            body.AddTorque(torqueAxis * rollTorque * torqueScale, ForceMode.Acceleration);
        }
    }

    private bool CanReceiveInput()
    {
        return !isDeathHidden &&
            (GameManager.Instance == null || GameManager.Instance.State == GameState.Running);
    }

    public void SetDeathHidden(bool hidden)
    {
        isDeathHidden = hidden;
        moveInput = Vector2.zero;
        boostHeld = false;
        jumpRequested = false;

        if (body != null)
        {
            if (hidden)
            {
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }

                body.isKinematic = true;
            }
            else
            {
                body.isKinematic = bodyWasKinematic;
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
            }
        }

        if (sphereCollider != null)
        {
            sphereCollider.enabled = hidden ? false : sphereColliderWasEnabled;
        }

        for (int i = 0; i < visualRenderers.Length; i++)
        {
            if (visualRenderers[i] != null)
            {
                visualRenderers[i].enabled = hidden ? false : visualRendererStates[i];
            }
        }
    }
}
