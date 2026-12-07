using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartUi : MonoBehaviour
{

    [SerializeField] private string StartScene = "RECEBA";

    // Opcional: arraste aqui o botao "Continuar". Ele fica desativado enquanto nao existir um save
    [SerializeField] private Button continueButton;

    private void Start()
    {
        if (continueButton != null)
            continueButton.interactable = SaveSystem.HasSave;
    }

    // Novo jogo: limpa o progresso em memoria e comeca do zero
    public void StartButton()
    {
        SaveSystem.NewGame();
        SceneManager.LoadScene(StartScene);
    }

    // Continuar: carrega o save e vai para a sala em que o jogador parou
    public void ContinueButton()
    {
        if (!SaveSystem.ContinueGame() && continueButton != null)
            continueButton.interactable = false;
    }

}
