using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuScript : MonoBehaviour
{
    bool gamePaused = false;
    [SerializeField] GameObject pauseMenu;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gamePaused == false)
            {
                PauseGame();
            }
            else
            {
                Continue();
            }
        }
    }

    void PauseGame()
    {
        gamePaused = true;
        pauseMenu.SetActive(true);
        
        // playerMovementScript.enabled = false;
    }

    public void Home()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene(0);
    }

    public void SaveGame()
    {
        SaveSystem.Save();
    }

    public void LoadGame()
    {
        Time.timeScale = 1;
        SaveSystem.ContinueGame();
    }

    public void Continue()
    {
        gamePaused = false;
        pauseMenu.SetActive(false);
        
        // playerMovementScript.enabled = true;
    }
}