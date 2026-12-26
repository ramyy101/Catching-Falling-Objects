using UnityEngine;
using UnityEngine.InputSystem;

public class Spawner : MonoBehaviour
{
    public GameObject fallingPrefab;
    public float spawnRange = 8f;
    public float spawnHeight = 10f;
    public float spawnRate = 1f;
    [SerializeField] private string fallingTag = "Falling";
    
    private bool IsUnsafeTemplate(GameObject template)
    {
        return template.GetComponent<PlayerInput>() != null
            || template.GetComponent<PlayerMovement>() != null
            || template.GetComponent<Spawner>() != null
            || template.GetComponent<Catcher>() != null;
    }

    void Start()
    {
        if (fallingPrefab != null && fallingPrefab.scene.IsValid())
        {
            // If a scene object is used as template, prevent collecting it.
            fallingPrefab.tag = "Untagged";
            fallingPrefab.SetActive(false);
            Collider templateCollider = fallingPrefab.GetComponent<Collider>();
            if (templateCollider != null)
            {
                templateCollider.enabled = false;
            }
        }

        InvokeRepeating("SpawnObject", 1f, spawnRate);
    }

    void SpawnObject()
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            spawnHeight,
            0
        );

        GameObject spawned;
        if (fallingPrefab == null || IsUnsafeTemplate(fallingPrefab))
        {
            // Build a clean collectible ball to avoid inheriting player/input scripts.
            spawned = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spawned.transform.position = spawnPos;

            if (fallingPrefab != null)
            {
                spawned.transform.localScale = fallingPrefab.transform.localScale;
                Renderer srcRenderer = fallingPrefab.GetComponent<Renderer>();
                Renderer dstRenderer = spawned.GetComponent<Renderer>();
                if (srcRenderer != null && dstRenderer != null && srcRenderer.sharedMaterial != null)
                {
                    dstRenderer.sharedMaterial = srcRenderer.sharedMaterial;
                }
            }
        }
        else
        {
            spawned = Instantiate(fallingPrefab, spawnPos, Quaternion.identity);
        }

        spawned.SetActive(true);

        // Force a consistent collectible setup regardless of prefab overrides.
        spawned.tag = fallingTag;

        // Strip player/spawner logic if template has wrong scripts.
        Spawner nestedSpawner = spawned.GetComponent<Spawner>();
        if (nestedSpawner != null)
        {
            nestedSpawner.enabled = false;
            Destroy(nestedSpawner);
        }

        PlayerMovement playerMovement = spawned.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
            Destroy(playerMovement);
        }

        PlayerInput playerInput = spawned.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            playerInput.enabled = false;
            Destroy(playerInput);
        }

        Catcher catcher = spawned.GetComponent<Catcher>();
        if (catcher != null)
        {
            catcher.enabled = false;
            Destroy(catcher);
        }

        Rigidbody rb = spawned.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = spawned.AddComponent<Rigidbody>();
        }
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.linearVelocity = Vector3.down * 5f;

        Collider col = spawned.GetComponent<Collider>();
        if (col == null)
        {
            col = spawned.AddComponent<SphereCollider>();
        }
        col.enabled = true;
        col.isTrigger = true;

        if (spawned.GetComponent<DestroyBelow>() == null)
        {
            spawned.AddComponent<DestroyBelow>();
        }
    }
}