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
        // Verifica se a tecla Escape foi pressionada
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
        
        // DICA: Como Time.timeScale continua 1, você pode desativar scripts de movimento aqui, por exemplo:
        // playerMovementScript.enabled = false;
    }

    public void Home()
    {
        // Garante que o tempo está normal ao mudar de cena (boa prática)
        Time.timeScale = 1; 
        SceneManager.LoadScene(0);
    }

    // Liga a um botao do menu de pause, se quiser um "Salvar" manual
    public void SaveGame()
    {
        SaveSystem.Save();
    }

        // Liga ao botão "carregar" do menu de pause
    public void LoadGame()
    {
        Time.timeScale = 1;
        SaveSystem.ContinueGame();
    }

    public void Continue()
    {
        gamePaused = false;
        pauseMenu.SetActive(false);
        
        // Reativa os movimentos do jogador aqui, se necessário:
        // playerMovementScript.enabled = true;
    }
}