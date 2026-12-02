using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

// public class FileDataHandler
// {
//    private string dataDirPath = "";

//    private string dataFileName = "";

//    public FileDataHandler(string dataDirPath, string dataFileName)
//    {
//     this.dataDirPath = dataDirPath;
//     this.dataFileName = dataFileName;
//    }

//    public GameData Load()
//    {
//         string fullPath = Path.Combine(dataDirPath, dataFileName);
//         GameData loadedData = null;
//         if(File.Exists(fullPath))
//         {
//             try
//             {
//                 string dataToLoad = "";
//                 using (FileStream stream = FileStream(fullPath, FileMode.Open))
//                 {
//                     using (StreamReader reader = new StreamReader(stream))
//                     {
//                         dataToLoad = reader.ReadToEnd();
//                     }
//                 }

//                 //deserialize the data from json back into C# project
//                 loadedData = JsonUtility.FromJson<GameData>(dataToLoad);
//             }
//             catch (Exception e)
//             {
//                 Debug.LogError("Erro ocorreu tentando carregar save do arquivo" + fullPath + "\n" + e);
//             }
//         }
//    }

//    public void Save(GameData data)
//    {
//         string fullPath = Path.Combine(dataDirPath, dataFileName);
//         try
//         {
//             //create the directory the file will be written to if it doesnt already exist
//             directory.CreateDirectory(Path.GetDirectoryName(fullPath));

//             //serialize the c# game data object into json
//             string dataToStore = JsonUtility.ToJson(data, true);

//             // Write the serialized data to the file
//             using (FIleStream stream = new FIleStream(fullPath, FileMode.Create))
//             {
//                 using (StreamWriter writer = new Streamwriter(stream))
//                 {
//                     writer.Write(dataToStore);
//                 }
//             }
//         }
//         catch (Exception e)
//         {
//             Debug.LogError("Erro ocorreu tentando salvar no arquivo" + fullPath + "\n" + e);
//         }
//    }
// }
