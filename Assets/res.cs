using UnityEngine;
using UnityEngine.SceneManagement;

public class res : MonoBehaviour
{
    public void restartGame()
    {


        Time.timeScale = 1f; 
        SceneManager.LoadScene(0);

    }
}
