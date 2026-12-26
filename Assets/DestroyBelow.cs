using UnityEngine;

public class DestroyBelow : MonoBehaviour
{
    private bool countedAsMiss;

    void Update()
    {
        if (countedAsMiss || transform.position.y >= -5f)
        {
            return;
        }

        countedAsMiss = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.BallMissed();
        }

        Destroy(gameObject);
    }
}