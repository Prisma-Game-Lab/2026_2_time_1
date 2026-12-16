using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class DialogoLogEntrada: MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TMP_Text _texto;

    private DialogoSequencia _sequencia;
    private bool _expandida;
    
    public void Configurar(DialogoSequencia sequencia)
    {
        _sequencia = sequencia;
       
        if(_sequencia.LinhasTotal == 0)
        {
            _texto.text = "";
            return;
        }

        
        _expandida = false;
        Atualizar();
        
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if(_sequencia.LinhasTotal <= 1)
        {
            return;
        }
        _expandida = !_expandida;     
        
        Atualizar();
    }

    private void Atualizar()
    {
        _texto.text = _expandida ? TextoCompleto() : TextoResumo();

    }

    private string TextoResumo()
    {
        DialogoLinha linha = _sequencia.RetornaLinha(0);
        string texto;

       
        if (string.IsNullOrEmpty(linha.Personagem))
        {
            texto = $"{linha.Texto}";
        }

        else
        {
            texto = $"<b>{linha.Personagem}</b>\n{linha.Texto}";
        } 
        
        if(_sequencia.LinhasTotal > 1)
        {
            texto = $"+ {texto}";
        }
    
        return texto;
    }
    
    private string TextoCompleto()
    {
        string ultimoPersonagem = null;
        string texto = "- ";

        for(int i = 0; i < _sequencia.LinhasTotal; i++)
        {
            DialogoLinha linha = _sequencia.RetornaLinha(i);

            if(!string.IsNullOrEmpty(linha.Personagem) && linha.Personagem != ultimoPersonagem)
            {
                if(i > 0)
                {
                    texto.TrimEnd('\n'); 
                }
                
            
                texto += $"<b>{linha.Personagem}</b>\n"; 
               
                
                ultimoPersonagem = linha.Personagem;
            }

            texto += $"{linha.Texto}\n";
        }
        
        return texto;
    }
 


}
