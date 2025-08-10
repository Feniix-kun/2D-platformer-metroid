using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class PlayerQuestLog : MonoBehaviour
{
    private List<Quest> activeQuests = new();

    public void AddQuest(Quest quest)
    {
        // Клонируем квест, чтобы не менять оригинал у NPC
        Quest newQuest = new Quest
        {
            questId = quest.questId,
            title = quest.title,
            description = quest.description,
            targetTag = quest.targetTag,
            targetCount = quest.targetCount,
            isCompleted = false,
            currentCount = 0
        };
        activeQuests.Add(newQuest);
        Debug.Log($"Квест '{quest.title}' добавлен.");
    }

    public bool HasQuest(string id)
    {
        return activeQuests.Exists(q => q.questId == id);
    }

    public void ReportProgress(string targetTag)
    {
        foreach (var quest in activeQuests)
        {
            if (!quest.isCompleted && quest.targetTag == targetTag)
            {
                quest.currentCount++;
                Debug.Log($"Прогресс по квесту '{quest.title}': {quest.currentCount}/{quest.targetCount}");
                if (quest.currentCount >= quest.targetCount)
                {
                    quest.isCompleted = true;
                    Debug.Log($"Квест '{quest.title}' выполнен!");
                }
            }
        }
    }

    public bool IsQuestCompleted(string questId)
    {
        var quest = activeQuests.Find(q => q.questId == questId);
        if (quest != null)
        {
            return quest.isCompleted;
        }
        return false;
    }

    public List<Quest> GetPlayerQuestLog()
    {
        return activeQuests;
    }

    public void SetPlayerQuestLog(List<Quest> quests)
    {
        activeQuests = quests;
    }
}