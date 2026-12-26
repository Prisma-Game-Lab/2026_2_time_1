using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuScript : MonoBehaviour
{
    bool gamePaused = false;
    [SerializeField] GameObject pauseMenu;

    [SerializeField] private PauseAudioController pauseAudio;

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
        pauseAudio.SetPaused(true);
        
        // playerMovementScript.enabled = false;
    }

    public void Home()
    {
        pauseAudio.SetPaused(false);
        gamePaused = false;
        SceneManager.LoadScene(0);  
    }

    public void SaveGame()
    {
        SaveSystem.Save();
    }

    public void LoadGame()
    {
        pauseAudio.SetPaused(false);
        gamePaused = false;
        SaveSystem.ContinueGame();
    }

    public void Continue()
    {
        gamePaused = false;
        pauseMenu.SetActive(false);
        pauseAudio.SetPaused(false);
        
        // playerMovementScript.enabled = true;
    }
}

