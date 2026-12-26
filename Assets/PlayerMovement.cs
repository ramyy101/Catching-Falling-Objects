using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{

    private Rigidbody rb;
    private float movementX;
    private float movementY;

    [SerializeField]public float speed = 500f;
    [SerializeField] private bool destroyOnCollect = false;
    [SerializeField] private string fallingTag = "Falling";
    [SerializeField] private float collectRadius = 1.7f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
        CollectNearby();
    }

    private bool IsCollectible(GameObject obj)
    {
        if (obj == null || obj == gameObject)
        {
            return false;
        }

        // Never collect the player or any object that owns input.
        if (obj.GetComponent<PlayerInput>() != null || obj.GetComponent<PlayerMovement>() != null)
        {
            return false;
        }

        //  return obj.CompareTag(fallingTag) || obj.GetComponent<DestroyBelow>() != null;
        return obj.CompareTag(fallingTag);
    }

    private void Collect(GameObject obj)
    {
        if (!IsCollectible(obj))
        {
            return;
        }

        Collider objCollider = obj.GetComponent<Collider>();
        if (objCollider != null && !objCollider.enabled)
        {
            return;
        }

        if (objCollider != null)
        {
            objCollider.enabled = false;
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.BallCaught();
        }

        if (destroyOnCollect)
        {
            Destroy(obj);
        }
        else
        {
            obj.SetActive(false);
        }
    }

    private void CollectNearby()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, collectRadius);
        for (int i = 0; i < hits.Length; i++)
        {
            Collect(hits[i].gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Collect(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Collect(collision.gameObject);
    }

}


