using System.Collections.Generic;
using UnityEngine;

//Log - Guarda as últimas sequências de diálogo exibidas

public static class DialogoLog
{
    public const int Capacidade = 10; //Mude se quiser aumentar ou diminuir o número de sequências do Log

    private static readonly List<DialogoSequencia> _sequencias = new List<DialogoSequencia>();

    public static IReadOnlyList<DialogoSequencia> Sequencias => _sequencias;

    public static void Registrar(DialogoSequencia sequencia)
    {
        if(sequencia == null)
        {
            return;
        }

        if (_sequencias.Contains(sequencia))
        {
            return;
        }

        _sequencias.Insert(0, sequencia); //Insere no início -> a mais nova será exibida primeiro

        if(_sequencias.Count > Capacidade)
        {
            _sequencias.RemoveAt(Capacidade);
        }

        Debug.Log($"[DialogoLog] '{sequencia.name}' registrada. Total: {_sequencias.Count}"); //Temporário para debug
    }

    //Garante que o log esteja vazio em cada nova sessão
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Inicializar()
    {
       DialogoPlayer.DialogoTerminado -= Registrar; //Garante que Registrar será executado apenas uma vez  por diálogo terminado
       DialogoPlayer.DialogoTerminado += Registrar;
       _sequencias.Clear();
    }
}

