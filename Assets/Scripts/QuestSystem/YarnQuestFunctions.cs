using UnityEngine;
using Yarn.Unity;

public class YarnQuestFunctions : MonoBehaviour
{
    public PlayerQuestLog questLog;

    [YarnFunction("is_quest_completed")]
    public static bool IsQuestCompleted(string questId)
    {
        var questLog = FindFirstObjectByType<PlayerQuestLog>();
        if (questLog == null)
        {
            Debug.LogWarning("PlayerQuestLog не найден.");
            return false;
        }

        return questLog.IsQuestCompleted(questId);
    }

    [YarnFunction("give_quest")]
    public static bool GiveQuest(string questId, string giverName)
    {
        var gameObject = GameObject.Find(giverName);
        if (gameObject == null) return false;
        var giver = gameObject.GetComponent<QuestGiver>();
        return giver != null && giver.TryGiveQuest(questId);
    }
}
