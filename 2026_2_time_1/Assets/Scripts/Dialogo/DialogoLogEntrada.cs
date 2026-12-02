using TMPro;
using UnityEngine;

public class DialogoLogEntrada: MonoBehaviour
{
    [SerializeField] private TMP_Text _texto;

    private DialogoSequencia _sequencia;

    public void Configurar(DialogoSequencia sequencia)
    {
        _sequencia = sequencia;
        DialogoLinha linha = _sequencia.RetornaLinha(0);

        if (string.IsNullOrEmpty(linha.Personagem))
        {
            _texto.text = $"{linha.Texto}";
            return;
        }
        
        _texto.text = $"<b>{linha.Personagem}</b>\n{linha.Texto}";
        
    }
}
