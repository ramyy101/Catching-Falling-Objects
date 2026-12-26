using UnityEngine;
using UnityEngine.SceneManagement;

public class exitt : MonoBehaviour
{
    public void ExitGame()
    {
        GameManager.savedScore = 0; // ✅ reset score on exit to main menu
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
}