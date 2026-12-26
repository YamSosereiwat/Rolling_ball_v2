using UnityEngine;

[DisallowMultipleComponent]
public sealed class HazardVolume : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (IsPlayer(other.gameObject))
        {
            KillPlayer(GetComponent<Collider>());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (IsPlayer(collision.gameObject))
        {
            KillPlayer(GetComponent<Collider>());
        }
    }

    public static bool IsHazard(Collider other)
    {
        if (other == null)
        {
            return false;
        }

        for (Transform current = other.transform; current != null; current = current.parent)
        {
            if (IsHazardTag(current.gameObject) ||
                IsNamedHazard(current.name) ||
                HasLavaMaterial(current.GetComponent<Renderer>()))
            {
                return true;
            }
        }

        foreach (Renderer renderer in other.GetComponentsInChildren<Renderer>(true))
        {
            if (HasLavaMaterial(renderer))
            {
                return true;
            }
        }

        return false;
    }

    public static void KillPlayer(Collider hazardCollider = null)
    {
        if (hazardCollider != null)
        {
            Debug.LogWarning(
                $"Player death triggered by '{hazardCollider.name}' under '{hazardCollider.transform.root.name}'.",
                hazardCollider);
        }

        if (RespawnManager.Instance == null)
        {
            RespawnManager.CreateInstance();
        }

        RespawnManager.Instance?.Die();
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

    private static bool IsHazardTag(GameObject target)
    {
        try
        {
            return target.CompareTag("Lava") || target.CompareTag("Hazard");
        }
        catch (UnityException)
        {
            return false;
        }
    }

    public static bool IsNamedHazard(string objectName)
    {
        return objectName.IndexOf("Axe", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
               objectName.IndexOf("SpikeTrapD", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
               objectName.IndexOf("PlatformSmall_003 (6)", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
               objectName.IndexOf("PlatformSmall_003(6)", System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool HasLavaMaterial(Renderer renderer)
    {
        if (renderer == null)
        {
            return false;
        }

        foreach (Material material in renderer.sharedMaterials)
        {
            if (material != null &&
                material.name.IndexOf("Lava", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }
}