using System.IO;
using sung_wook.Utils;
using UnityEngine;

public class GameData
{
    private int testNum;
}


public class DataManager : MonoSingleton<DataManager>
{
    public static readonly string PATH = Application.persistentDataPath + "/";

    private string fileName = "GameData";
    private GameData nowGameData = new GameData();

    protected override void Awake()
    {
        base.Awake();
    }

    public void SaveData()
    {
        string data = JsonUtility.ToJson(nowGameData);
        File.WriteAllText(PATH + fileName, data);
    }

    public void LoadData()
    {
       string data = File.ReadAllText(PATH + fileName);
       nowGameData = JsonUtility.FromJson<GameData>(data);
    }

}
