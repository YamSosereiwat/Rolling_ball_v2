using UnityEngine;

public sealed class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);
    [SerializeField] private bool lookAtTarget = true;
    [SerializeField, Min(0f)] private float lookAtHeight = 0.5f;
    [SerializeField, Min(0f)] private float cameraYawFollowSpeed = 8f;

    private float cameraYaw;
    private bool hasCameraYaw;

    private void OnEnable()
    {
        cameraYaw = transform.eulerAngles.y;
        hasCameraYaw = true;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                player = GameObject.Find("Player");
            }

            if (player != null)
            {
                target = player.transform;
            }
        }

        if (target == null)
        {
            return;
        }

        if (!hasCameraYaw)
        {
            cameraYaw = transform.eulerAngles.y;
            hasCameraYaw = true;
        }

        PlayerController playerController = target.GetComponent<PlayerController>();
        float targetYaw = playerController != null
            ? playerController.FacingYaw
            : target.eulerAngles.y;
        cameraYaw = Mathf.LerpAngle(
            cameraYaw,
            targetYaw,
            1f - Mathf.Exp(-cameraYawFollowSpeed * Time.deltaTime));

        Quaternion targetOrientation = Quaternion.Euler(0f, cameraYaw, 0f);
        Vector3 desiredPosition = target.position + targetOrientation * offset;
        transform.position = desiredPosition;

        if (!lookAtTarget)
        {
            return;
        }

        Vector3 lookDirection = target.position + Vector3.up * lookAtHeight - transform.position;
        if (lookDirection.sqrMagnitude <= 0f)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(lookDirection, Vector3.up);
    }
}
