using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pause : MonoBehaviour
{


    public void PauseGame()
    {
        GameManager.savedScore = GameManager.instance.score; // ✅ save score
        Time.timeScale = 0f;
        SceneManager.LoadScene(2);
    }
}