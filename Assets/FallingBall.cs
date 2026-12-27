using UnityEngine;

public sealed class FallingBall : MonoBehaviour
{
    bool resolved;
    void OnCollisionEnter(Collision contact)
    {
        if (resolved || !GameManager.Instance || !GameManager.Instance.Playing)
            return;
        bool caught = contact.collider.GetComponent<Catcher>() != null;
        if (!caught && contact.collider.name != "Floor")
            return;
        resolved = true;
        GameManager.Instance.Resolve(caught);
        Destroy(gameObject);
    }
}
