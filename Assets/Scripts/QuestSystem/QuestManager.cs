using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    private Dictionary<string, Quest> activeQuests = new Dictionary<string, Quest>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddQuest(Quest quest)
    {
        if (!activeQuests.ContainsKey(quest.questId))
        {
            activeQuests.Add(quest.questId, quest);
            Debug.Log($" вест добавлен: {quest.title}");
        }
    }

    public void CompleteQuest(string questId)
    {
        if (activeQuests.TryGetValue(questId, out Quest quest))
        {
            quest.isCompleted = true;
            Debug.Log($" вест завершЄн: {quest.title}");
        }
    }

    public bool IsQuestCompleted(string questId)
    {
        return activeQuests.ContainsKey(questId) && activeQuests[questId].isCompleted;
    }

    public bool HasQuest(string questId)
    {
        return activeQuests.ContainsKey(questId);
    }
}
