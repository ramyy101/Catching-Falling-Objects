using UnityEngine;
using UnityEngine.SceneManagement;

public class resume : MonoBehaviour
{
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // ✅ Start() will restore savedScore
    }
}