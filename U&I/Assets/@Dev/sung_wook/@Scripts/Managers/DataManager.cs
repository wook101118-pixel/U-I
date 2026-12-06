using System;
using System.IO;
using sung_wook.Utils;
using UnityEngine;

[Serializable]
public class GameData
{
    public string lastStageScene;
    public int    highestClearedStage;
    public float  playTime;
    public string savedAt;
}


public class DataManager : MonoSingleton<DataManager>
{
    private const int   NoSlot = -1;

    private int         currentSlot = NoSlot;
    private GameData    nowGameData;

    public bool         HasCurrentSlot => currentSlot != NoSlot;
    public float        PlayTime       => HasCurrentSlot ? nowGameData.playTime : 0f;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Update()
    {
        if (!HasCurrentSlot) return;

        nowGameData.playTime += Time.unscaledDeltaTime;
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }

    public static int GetStageNumber(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return 0;

        int index = sceneName.LastIndexOf('_');

        if (index < 0) return 0;

        return int.TryParse(sceneName.Substring(index + 1), out int number) ? number : 0;
    }

    public bool TryLoadSlot(int slot, out GameData data)
    {
        data = null;

        string path = GetSlotPath(slot);

        if (!File.Exists(path)) return false;

        try
        {
            data = JsonUtility.FromJson<GameData>(File.ReadAllText(path));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"세이브 슬롯 {slot}을 읽지 못했습니다. {e.Message}");
        }

        if (data == null || string.IsNullOrEmpty(data.lastStageScene))
        {
            data = null;
            return false;
        }

        return true;
    }

    public GameData SelectSlot(int slot, string firstStageScene)
    {
        if (!TryLoadSlot(slot, out GameData data))
        {
            data = new GameData { lastStageScene = firstStageScene };
        }

        currentSlot = slot;
        nowGameData = data;
        SaveData();

        return data;
    }

    public void ReleaseSlot()
    {
        SaveData();
        currentSlot = NoSlot;
        nowGameData = null;
    }

    public void DeleteSlot(int slot)
    {
        if (slot == currentSlot)
        {
            currentSlot = NoSlot;
            nowGameData = null;
        }

        try
        {
            File.Delete(GetSlotPath(slot));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"세이브 슬롯 {slot}을 지우지 못했습니다. {e.Message}");
        }
    }

    public void RecordStageEntered(string sceneName)
    {
        if (!HasCurrentSlot) return;

        nowGameData.lastStageScene = sceneName;
        SaveData();
    }

    public void RecordStageCleared(string sceneName)
    {
        if (!HasCurrentSlot) return;

        nowGameData.highestClearedStage = Mathf.Max(nowGameData.highestClearedStage, GetStageNumber(sceneName));
        SaveData();
    }

    public void SaveData()
    {
        if (!HasCurrentSlot) return;

        nowGameData.savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        try
        {
            File.WriteAllText(GetSlotPath(currentSlot), JsonUtility.ToJson(nowGameData));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"세이브 슬롯 {currentSlot}에 저장하지 못했습니다. {e.Message}");
        }
    }

    private static string GetSlotPath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"SaveSlot_{slot}.json");
    }
}
