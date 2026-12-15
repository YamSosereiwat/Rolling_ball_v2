using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class Checkpoint : MonoBehaviour
{
    [SerializeField, Min(0)] private int checkpointIndex;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private string playerTag = "Player";

    [Header("Visual state")]
    [SerializeField] private Renderer checkpointRenderer;
    [SerializeField] private Color inactiveColor = new Color(1f, 0.6f, 0f);
    [SerializeField] private Color activeColor = new Color(0.2f, 1f, 0.9f);

    private Collider triggerCollider;
    private MaterialPropertyBlock propertyBlock;

    private void Reset()
    {
        Collider collider = GetComponent<Collider>();
        collider.isTrigger = true;
        respawnPoint = transform;
    }

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();
        triggerCollider.isTrigger = true;

        if (respawnPoint == null)
        {
            respawnPoint = transform;
        }

        propertyBlock = new MaterialPropertyBlock();
        SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
        {
            return;
        }
        SetActive(true);
    }

    public void SetActive(bool active)
    {
        if (checkpointRenderer == null)
        {
            return;
        }

        checkpointRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor("_Color", active ? activeColor : inactiveColor);
        propertyBlock.SetColor("_BaseColor", active ? activeColor : inactiveColor);
        propertyBlock.SetColor("_EmissionColor", active ? activeColor : inactiveColor);
        checkpointRenderer.SetPropertyBlock(propertyBlock);
    }

    public int CheckpointIndex => checkpointIndex;
}
