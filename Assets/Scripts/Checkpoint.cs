using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class Checkpoint : MonoBehaviour
{
    [SerializeField, Min(1)] private int checkpointIndex = 1;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private string playerTag = "Player";

    private void Awake()
    {
        ConfigureCollider();
        if (respawnPoint == null)
        {
            respawnPoint = transform;
        }
    }

    public void Configure(int index, Transform spawnPoint)
    {
        checkpointIndex = index;
        respawnPoint = spawnPoint != null ? spawnPoint : transform;
        ConfigureCollider();
    }

    private void ConfigureCollider()
    {
        Collider[] colliders = GetComponents<Collider>();
        foreach (Collider collider in colliders)
        {
            if (collider is MeshCollider meshCollider)
            {
                meshCollider.convex = true;
            }

            collider.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other.gameObject))
        {
            return;
        }

        if (RespawnManager.Instance == null)
        {
            RespawnManager.CreateInstance();
        }

        RespawnManager.Instance?.SetCheckpoint(checkpointIndex, respawnPoint);
    }

    private bool IsPlayer(GameObject other)
    {
        try
        {
            return other.CompareTag(playerTag) || other.GetComponentInParent<PlayerController>() != null;
        }
        catch (UnityException)
        {
            return other.GetComponentInParent<PlayerController>() != null;
        }
    }
}