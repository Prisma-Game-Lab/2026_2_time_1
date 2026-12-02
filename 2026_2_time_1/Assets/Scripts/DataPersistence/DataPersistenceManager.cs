using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

// public class DataPersistenceManager : MonoBehaviour
// {

//     private GameData GameData;

//     private List<IDataPersistence> dataPersistenceObjects;

//     public static DataPersistenceManager instance { get; private set; }

//     private void Awake()
//     {
//         if (instance != null)
//         {
//             Debug.LogError("mais de um data persistence manager nessa cena");
//         }
//         instance = this;
//     }

//     private void Start()
//     {
//         this.dataPersistenceObjects = FindAllDataPersistenceObjects();
//         LoadGame();
//     }

//     public void NewGame()
//     {
//         this.GameData = new GameData();
//     }


//     public void LoadGame()
//     {
//         //to-do - load any saved data from a file using data handler

//         //if no data can be loaded, initialize to a new game
//         if (this.GameData == null)
//         {
//             Debug.Log("Arquivo nao encontrado");
//             NewGame();
//         }

//         //push the loaded data to all other scripts that need it
//         foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
//         {
//             dataPersistenceObj.LoadData(gameData);
//         }
//     }

//     public void SaveGame()
//     {
//         //pass the data to other scripts so they can update it
//          foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
//         {
//             dataPersistenceObj.SaveData(ref gameData);
//         }

//         //to-do - save that data to a file using the data handler
//     }

//     private void OnApplicationQuit()
//     {
//         SaveGame();
//     }

//     private List<IDataPersistence> FindAllDataPersistenceObjects()
//     {
//         IEnumerable<IDataPersistence> dataPersistenceObjects = FindObjectsOfType<MonoBehaviour>()
//         .OfType<IDataPersistence>();

//         return new List<IDataPersistence>(dataPersistenceObjects);
//     }
// }
