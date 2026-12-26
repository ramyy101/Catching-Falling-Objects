using UnityEngine;

public class Catcher : MonoBehaviour
{
    [SerializeField] private string catchTag = "Falling";

    private void TryCatch(GameObject obj)
    {
        if (!obj.CompareTag(catchTag))
        {
            return;
        }
        GameManager.instance.BallCaught();
        

        Debug.Log("Caught: " + obj.name + " | Tag: " + obj.tag);
        Destroy(obj);
    }

    void OnTriggerEnter(Collider other)
    {
        TryCatch(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        TryCatch(collision.gameObject);
    }

}