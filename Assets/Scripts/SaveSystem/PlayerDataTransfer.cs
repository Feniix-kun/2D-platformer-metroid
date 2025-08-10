//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class PlayerDataTransfer : MonoBehaviour
//{
//    public static PlayerDataTransfer Instance { get; private set; }

//    private PlayerStatsData savedPlayerData;
//    private List<Quest> savedQuests;
//    public bool HasLoadedData { get; private set; } = false;

//    private void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//            DontDestroyOnLoad(gameObject);
//            SceneManager.sceneLoaded += OnSceneLoaded;
//        }
//        else
//        {
//            Destroy(gameObject);
//        }
//    }

//    private void OnDestroy()
//    {
//        SceneManager.sceneLoaded -= OnSceneLoaded;
//    }

//    public void StoreDataFromPlayer()
//    {
//        var player = FindFirstObjectByType<PlayerStats>();
//        if (player == null) return;

//        savedPlayerData = player.GetPlayersData();
//        savedQuests = player.GetQuestList();
//        HasLoadedData = false; // сброс флага, чтобы потом можно было загрузить
//    }

//    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
//    {
//        ApplyDataToPlayer();
//    }

//    public void ApplyDataToPlayer()
//    {
//        var player = FindFirstObjectByType<PlayerStats>();
//        if (player == null) return;

//        player.SetPlayersData(savedPlayerData, savedQuests);
//        HasLoadedData = true;
//    }
//}

using System.Collections.Generic;
using System.IO;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class PlayerDataTransfer : MonoBehaviour
{
    public static PlayerDataTransfer Instance { get; private set; }

    //public int coinAmount;
    //public int healPotionAmount;
    //public float currentHealth;
    //public int damage;
    //public int defense;
    //public float maxHealth;
    //public List<Quest> activeQuests;

    private PlayerStatsData playerStatsData;
    private List<Quest> activeQuests;
    private YarnVariablesSaver yarnSaver;

    public bool HasLoadedData { get; private set; } = false;


    private void Start()
    {
        //SceneManager.LoadScene("Village");
    }

    private void Awake()
    {
        Debug.Log("PlayerDataTransfer Awake called");
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("Instance set");
            yarnSaver = FindAnyObjectByType<YarnVariablesSaver>();
            if (yarnSaver == null)
                Debug.LogError("YarnVariablesSaver не найден в сцене!");
        }
        else
        {
            Destroy(gameObject);
            Debug.Log("Duplicate PlayerDataTransfer destroyed");
        }
    }

    public void StoreDataFromPlayer()
    {
        Debug.Log("test");
        var stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null)
        {
            playerStatsData = stats.GetPlayersData();
            activeQuests = stats.GetQuestList();
            yarnSaver.SaveVariables("dialogue");
            HasLoadedData = true;
            
        }
    }

    public void ApplyDataToPlayer()
    {
        var stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null)
        {
            stats.SetPlayersData(playerStatsData, activeQuests);
            yarnSaver.LoadVariables("dialogue");
        }
    }

    [YarnCommand("saveGame")]
    public void SavePlayerData()
    {
        var stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null)
        {
            playerStatsData = stats.GetPlayersData();
            activeQuests = stats.GetQuestList();
            SaveToFile(playerStatsData, activeQuests);
            yarnSaver.SaveVariables("saveData");
        }
        Debug.Log("saveTest");
    }

    private void SaveToFile(PlayerStatsData statsData, List<Quest> quests)
    {
        Debug.Log(statsData.Coin.ToString());
        Debug.Log(statsData.Potion.ToString());
        SaveData data = new SaveData
        {
            statsData = statsData,
            questList = quests
        };

        string json = JsonUtility.ToJson(data, true);
        string path = Application.persistentDataPath + "/saveData.json";
        File.WriteAllText(path, json);
        Debug.Log("Game data saved to: " + path);
    }

    public void LoadPlayerData()
    {
        string path = Application.persistentDataPath + "/saveData.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            playerStatsData = data.statsData;
            activeQuests = data.questList;

            var stats = FindFirstObjectByType<PlayerStats>();
            if (stats != null)
            {
                stats.SetPlayersData(playerStatsData, activeQuests);
            }

            yarnSaver.LoadVariables("saveData");
            Debug.Log("Game data loaded from: " + path);
        }
        else
        {
            Debug.LogWarning("Save file not found at " + path);
        }
    }

    public bool CheckSave(string fileName)
    {
        return File.Exists(Application.persistentDataPath + $"/{fileName}.json");
    }


    public void DestroySingleton()
    {
        Destroy(gameObject);
    }

}
