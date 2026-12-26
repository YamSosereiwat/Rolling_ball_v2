using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance { get; private set; }

    [SerializeField] private string lavaMaterialName = "Lava";

    private readonly Dictionary<int, Spawn> checkpointSpawns = new Dictionary<int, Spawn>();
    private Transform player;
    private Rigidbody playerBody;
    private Spawn initialSpawn;
    private bool hasInitialSpawn;
    private int activeCheckpointIndex = -1;
    private float deathGraceUntil;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void CreateInstance()
    {
        if (Instance == null)
        {
            new GameObject("RespawnManager").AddComponent<RespawnManager>();
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        ResetScene();
    }

    private void Start()
    {
        ResetScene();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single)
        {
            ResetScene();
        }
    }

    private void ResetScene()
    {
        checkpointSpawns.Clear();
        activeCheckpointIndex = -1;
        hasInitialSpawn = false;
        deathGraceUntil = 0f;
        player = FindPlayer();
        playerBody = player != null ? player.GetComponent<Rigidbody>() : null;

        if (player != null)
        {
            SetInitialSpawn(player.position, player.rotation);
        }

        GameObject initialSpawnObject = FindTaggedObject("InitialSpawn");
        if (initialSpawnObject != null)
        {
            SetInitialSpawn(initialSpawnObject.transform.position, initialSpawnObject.transform.rotation);
        }

        ConfigureCheckpoints();
        ConfigureFinish();
        ConfigureHazards();
    }

    private void EnsurePlayer()
    {
        if (player != null)
        {
            return;
        }

        player = FindPlayer();
        playerBody = player != null ? player.GetComponent<Rigidbody>() : null;
        if (player != null && !hasInitialSpawn)
        {
            SetInitialSpawn(player.position, player.rotation);
        }
    }

    private void SetInitialSpawn(Vector3 position, Quaternion rotation)
    {
        initialSpawn = new Spawn(position, rotation);
        hasInitialSpawn = true;
    }

    private void ConfigureCheckpoints()
    {
        ConfigureCheckpoint(1, "tag1");
        ConfigureCheckpoint(2, "tag2");
    }

    private void ConfigureCheckpoint(int index, string tag)
    {
        GameObject checkpointObject = FindTaggedObject(tag);
        if (checkpointObject == null)
        {
            return;
        }

        Checkpoint checkpoint = checkpointObject.GetComponent<Checkpoint>();
        if (checkpoint == null)
        {
            checkpoint = checkpointObject.AddComponent<Checkpoint>();
        }

        checkpoint.Configure(index, checkpointObject.transform);
    }

    private void ConfigureFinish()
    {
        GameObject finishObject = FindTaggedObject("Finish");
        if (finishObject == null)
        {
            return;
        }

        if (finishObject.GetComponent<FinishZone>() == null)
        {
            finishObject.AddComponent<FinishZone>();
        }

        ConfigureTriggerCollider(finishObject);
    }

    private void ConfigureHazards()
    {
        ConfigureNamedHazards();

        foreach (Renderer renderer in FindObjectsByType<Renderer>(
                     FindObjectsInactive.Exclude,
                     FindObjectsSortMode.None))
        {
            if (IsNamedHazard(renderer.transform) ||
                (!IsTaggedHazard(renderer.transform) && !UsesLavaMaterial(renderer)))
            {
                continue;
            }

            BoxCollider trigger = renderer.GetComponent<BoxCollider>();
            if (trigger == null)
            {
                trigger = renderer.gameObject.AddComponent<BoxCollider>();
            }

            Bounds bounds = renderer.localBounds;
            trigger.center = bounds.center;
            trigger.size = MinimumTriggerSize(bounds.size);
            trigger.isTrigger = true;
        }
    }

    private void ConfigureNamedHazards()
    {
        HashSet<Transform> hazardRoots = new HashSet<Transform>();
        foreach (Transform target in FindObjectsByType<Transform>(
                     FindObjectsInactive.Exclude,
                     FindObjectsSortMode.None))
        {
            Transform hazardRoot = FindNamedHazardRoot(target);
            if (hazardRoot != null)
            {
                hazardRoots.Add(hazardRoot);
            }
        }

        foreach (Transform hazardRoot in hazardRoots)
        {
            ConfigureNamedHazard(hazardRoot);
        }
    }

    private static void ConfigureNamedHazard(Transform hazardRoot)
    {
        Bounds bounds = default;
        bool hasBounds = false;
        bool configuredRendererTrigger = false;

        foreach (Renderer renderer in hazardRoot.GetComponentsInChildren<Renderer>(true))
        {
            if (!renderer.enabled || !renderer.gameObject.activeInHierarchy)
            {
                continue;
            }

            BoxCollider rendererTrigger = renderer.GetComponent<BoxCollider>();
            if (rendererTrigger == null)
            {
                rendererTrigger = renderer.gameObject.AddComponent<BoxCollider>();
            }

            Bounds rendererBounds = renderer.localBounds;
            rendererTrigger.center = rendererBounds.center;
            rendererTrigger.size = MinimumTriggerSize(rendererBounds.size);
            rendererTrigger.isTrigger = true;
            configuredRendererTrigger = true;
        }

        if (configuredRendererTrigger)
        {
            return;
        }

        foreach (Collider collider in hazardRoot.GetComponentsInChildren<Collider>(true))
        {
            if (!collider.enabled || !collider.gameObject.activeInHierarchy)
            {
                continue;
            }

            EncapsulateTransformedBounds(
                collider.bounds,
                null,
                hazardRoot,
                ref bounds,
                ref hasBounds);
        }

        if (!hasBounds)
        {
            bounds = new Bounds(Vector3.zero, Vector3.one);
        }

        BoxCollider trigger = hazardRoot.GetComponent<BoxCollider>();
        if (trigger == null)
        {
            trigger = hazardRoot.gameObject.AddComponent<BoxCollider>();
        }

        trigger.center = bounds.center;
        trigger.size = MinimumTriggerSize(bounds.size);
        trigger.isTrigger = true;
    }

    private static void EncapsulateTransformedBounds(
        Bounds sourceBounds,
        Transform sourceTransform,
        Transform targetTransform,
        ref Bounds targetBounds,
        ref bool hasBounds)
    {
        for (int corner = 0; corner < 8; corner++)
        {
            Vector3 sourcePoint = new Vector3(
                (corner & 1) == 0 ? sourceBounds.min.x : sourceBounds.max.x,
                (corner & 2) == 0 ? sourceBounds.min.y : sourceBounds.max.y,
                (corner & 4) == 0 ? sourceBounds.min.z : sourceBounds.max.z);
            Vector3 worldPoint = sourceTransform != null
                ? sourceTransform.TransformPoint(sourcePoint)
                : sourcePoint;
            Vector3 targetPoint = targetTransform.InverseTransformPoint(worldPoint);

            if (!hasBounds)
            {
                targetBounds = new Bounds(targetPoint, Vector3.zero);
                hasBounds = true;
            }
            else
            {
                targetBounds.Encapsulate(targetPoint);
            }
        }
    }

    private static Vector3 MinimumTriggerSize(Vector3 size)
    {
        return new Vector3(
            Mathf.Max(size.x, 0.1f),
            Mathf.Max(size.y, 0.1f),
            Mathf.Max(size.z, 0.1f));
    }

    private static void ConfigureTriggerCollider(GameObject target)
    {
        Collider[] colliders = target.GetComponents<Collider>();
        foreach (Collider collider in colliders)
        {
            if (collider is MeshCollider meshCollider)
            {
                meshCollider.convex = true;
            }

            collider.isTrigger = true;
        }

        if (colliders.Length == 0)
        {
            BoxCollider trigger = target.AddComponent<BoxCollider>();
            trigger.size = new Vector3(2f, 3f, 2f);
            trigger.isTrigger = true;
        }
    }

    private bool UsesLavaMaterial(Renderer renderer)
    {
        foreach (Material material in renderer.sharedMaterials)
        {
            if (material != null &&
                material.name.IndexOf(lavaMaterialName, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsTaggedHazard(Transform target)
    {
        for (Transform current = target; current != null; current = current.parent)
        {
            if (HasTag(current.gameObject, "Lava") || HasTag(current.gameObject, "Hazard"))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsNamedHazard(Transform target)
    {
        for (Transform current = target; current != null; current = current.parent)
        {
            if (IsNamedHazardObject(current.name))
            {
                return true;
            }
        }

        return false;
    }

    private static Transform FindNamedHazardRoot(Transform target)
    {
        for (Transform current = target; current != null; current = current.parent)
        {
            if (IsNamedHazardObject(current.name))
            {
                return current;
            }
        }

        return null;
    }

    private static bool IsNamedHazardObject(string objectName)
    {
        return HazardVolume.IsNamedHazard(objectName);
    }

    private static bool HasTag(GameObject target, string tag)
    {
        try
        {
            return target.CompareTag(tag);
        }
        catch (UnityException)
        {
            return false;
        }
    }

    private static GameObject FindTaggedObject(string tag)
    {
        try
        {
            return GameObject.FindGameObjectWithTag(tag);
        }
        catch (UnityException)
        {
            return null;
        }
    }

    private static Transform FindPlayer()
    {
        GameObject taggedPlayer = FindTaggedObject("Player");
        if (taggedPlayer != null)
        {
            return taggedPlayer.transform;
        }

        PlayerController[] controllers = FindObjectsByType<PlayerController>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None);
        if (controllers.Length == 0)
        {
            return null;
        }

        try
        {
            controllers[0].gameObject.tag = "Player";
        }
        catch (UnityException)
        {
            Debug.LogError("The Player tag is not defined. Add it in Project Settings > Tags and Layers.");
        }

        return controllers[0].transform;
    }

    public void SetCheckpoint(int checkpointIndex, Transform respawnPoint)
    {
        if (respawnPoint == null)
        {
            Debug.LogError("Cannot activate a checkpoint with no respawn point.");
            return;
        }

        EnsurePlayer();
        if (player == null)
        {
            Debug.LogError("Cannot activate a checkpoint because no player was found.");
            return;
        }

        checkpointSpawns[checkpointIndex] = GetCheckpointSpawn(respawnPoint);
        if (checkpointIndex > activeCheckpointIndex)
        {
            activeCheckpointIndex = checkpointIndex;
        }
    }

    private Spawn GetCheckpointSpawn(Transform respawnPoint)
    {
        SphereCollider playerCollider = player.GetComponent<SphereCollider>();
        float playerRadius = playerCollider != null
            ? playerCollider.radius * Mathf.Max(
                Mathf.Abs(player.lossyScale.x),
                Mathf.Abs(player.lossyScale.y),
                Mathf.Abs(player.lossyScale.z))
            : 0.5f;
        Vector3 centerOffset = playerCollider != null
            ? respawnPoint.rotation * Vector3.Scale(playerCollider.center, player.lossyScale)
            : Vector3.zero;

        Vector3 position = respawnPoint.position + Vector3.up * (playerRadius + 0.1f);
        Vector3 rayOrigin = respawnPoint.position + Vector3.up * (playerRadius + 2f);
        RaycastHit[] hits = Physics.RaycastAll(
            rayOrigin,
            Vector3.down,
            20f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        bool foundGround = false;
        float closestHitDistance = float.MaxValue;
        RaycastHit groundHit = default;
        foreach (RaycastHit hit in hits)
        {
            if (hit.rigidbody == playerBody || Vector3.Dot(hit.normal, Vector3.up) < 0.5f)
            {
                continue;
            }

            if (hit.distance < closestHitDistance)
            {
                groundHit = hit;
                closestHitDistance = hit.distance;
                foundGround = true;
            }
        }

        if (foundGround)
        {
            position = groundHit.point + groundHit.normal * (playerRadius + 0.05f);
        }

        position -= centerOffset;
        return new Spawn(position, respawnPoint.rotation);
    }

    public void Die()
    {
        if (Time.unscaledTime < deathGraceUntil)
        {
            return;
        }

        deathGraceUntil = Time.unscaledTime + 0.75f;
        Respawn();
    }

    public void Respawn()
    {
        EnsurePlayer();
        if (player == null)
        {
            Debug.LogError("Cannot respawn because no PlayerController was found in the active scene.");
            return;
        }

        Spawn spawn = initialSpawn;
        if (activeCheckpointIndex >= 0 &&
            checkpointSpawns.TryGetValue(activeCheckpointIndex, out Spawn checkpointSpawn))
        {
            spawn = checkpointSpawn;
        }

        if (playerBody != null)
        {
            playerBody.linearVelocity = Vector3.zero;
            playerBody.angularVelocity = Vector3.zero;
            playerBody.position = spawn.Position;
            playerBody.rotation = spawn.Rotation;
        }

        player.SetPositionAndRotation(spawn.Position, spawn.Rotation);
        Physics.SyncTransforms();
    }

    private readonly struct Spawn
    {
        public Spawn(Vector3 position, Quaternion rotation)
        {
            Position = position;
            Rotation = rotation;
        }

        public Vector3 Position { get; }
        public Quaternion Rotation { get; }
    }
}