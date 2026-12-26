using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class FinishZone : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void Awake()
    {
        ConfigureCollider();
    }

    private void ConfigureCollider()
    {
        foreach (Collider collider in GetComponents<Collider>())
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

        if (GameManager.Instance == null)
        {
            GameManager.CreateInstance();
        }

        GameManager.Instance?.WinGame();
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