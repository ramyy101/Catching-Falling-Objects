using UnityEngine;

public sealed class FallingBall : MonoBehaviour
{
    bool resolved;
    void OnCollisionEnter(Collision contact)
    {
        if (resolved) return;
        bool caught = contact.collider.GetComponent<Catcher>() != null;
        if (!caught && contact.collider.name != "Floor") return;
        resolved = true;
        GameManager.Instance.Resolve(caught);
        Destroy(gameObject);
    }
}
