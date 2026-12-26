using UnityEngine;

public class RandomFallingObjects : MonoBehaviour
{
    public float minForce = 5f;
    public float maxForce = 15f;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        float difficultyMultiplier = 50f + (GameManager.instance.score / 10f);

        float force = Random.Range(minForce, maxForce) * difficultyMultiplier;
        rb.AddForce(Vector3.down * force, ForceMode.Impulse);

        Vector3 randomDirection = new Vector3(
            Random.Range(-2f, 2f),
            0f,
            Random.Range(-2f, 2f)
        );

        rb.AddForce(randomDirection, ForceMode.Impulse);
    }
}
