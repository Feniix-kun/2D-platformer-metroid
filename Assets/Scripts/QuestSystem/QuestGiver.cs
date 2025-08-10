using UnityEngine;
using Yarn.Unity;

public class QuestGiver : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private PlayerQuestLog playerLog;
    public Quest[] quests;

    public bool TryGiveQuest(string questId)
    {
        foreach (var quest in quests)
        {
            if (quest.questId == questId && !playerLog.HasQuest(questId))
            {
                playerLog.AddQuest(quest);
                Debug.Log($"Êגוסע '{quest.title}' גûהאם");
                return true;
            }
        }
        return false;
    }

    //[YarnCommand("give_quest")]
    //public void GiveQuestToPlayer()
    //{
    //    if(dialogueRunner.VariableStorage.TryGetValue("$nextQuestId", out Yarn.Value val))
    //    {

    //    }
    //    var variable = dialogueRunner.GetVariable("$nextQuestId");
    //    if (variable == null) return;
    //    var questId = variable.AsString;
    //    foreach (var quest in quests)
    //    {
    //        if (quest.questId == questId)
    //        {
    //            if (!playerLog.HasQuest(quest.questId))
    //            {
    //                playerLog.AddQuest(quest);
    //                Debug.Log($"Êגוסע '{quest.title}' גûהאם");
    //            } 
    //            break;
    //        }
    //    }
    //}
    //[YarnCommand("give_quest")]
    //public void GiveQuestToPlayer(string questId)
    //{
    //    foreach (var quest in quests)
    //    {
    //        if (quest.questId == questId && !playerLog.HasQuest(questId))
    //        {
    //            playerLog.AddQuest(quest);
    //            Debug.Log($"Êגוסע '{quest.title}' גûהאם");
    //            break;
    //        }
    //    }
    //}
}
