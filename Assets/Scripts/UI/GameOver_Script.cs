using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class GameOver_Script : MonoBehaviour
{

    public void RestartButton()
    {
        SceneManager.LoadScene("GameLevel 1");
    }

    public void MainMenuButton()
    {
        SceneManager.LoadScene("MainMenu"); // Change and redirect to main menu
    }

    public void EnableGameOverScreen()
    {
        Cursor.lockState = CursorLockMode.None;
        gameObject.SetActive(true);
    }

    public void DisabledGameOverScreen()
    {
        Cursor.lockState = CursorLockMode.Locked;
        gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
