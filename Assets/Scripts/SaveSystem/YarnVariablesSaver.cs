using Yarn.Unity;
using UnityEngine;

public class YarnVariablesSaver : MonoBehaviour
{
    private DialogueRunner dialogueRunner;

    private void Awake()
    {
        //dialogueRunner = FindAnyObjectByType<DialogueRunner>();
        //if (dialogueRunner != null)
        //{
        //    Debug.LogError("DialogueRunner найден");
        //}
        //else
        //{
        //    Debug.LogError("DialogueRunner не найден");
        //}
    }

    public void SaveVariables(string saveFileName)
    {
        GetDialogueRunner();
        if (dialogueRunner != null)
        {
            dialogueRunner.SaveStateToPersistentStorage(saveFileName);
            Debug.Log($"ѕеременные сохранены в {saveFileName}");
        }
        else
        {
            Debug.LogError("DialogueRunner не найден. —охранение невозможно.");
        }
    }

    public void LoadVariables(string saveFileName)
    {
        GetDialogueRunner();
        if (dialogueRunner != null)
        {
            bool loaded = dialogueRunner.LoadStateFromPersistentStorage(saveFileName);
            if (loaded)
                Debug.Log($"ѕеременные загружены из {saveFileName}");
            else
                Debug.LogWarning($"Ќе удалось загрузить переменные из {saveFileName}");
        }
        else
        {
            Debug.Log("DialogueRunner не найден. «агрузка невозможна.");
        }
    }

    private void GetDialogueRunner()
    {
        dialogueRunner = FindAnyObjectByType<DialogueRunner>();
        if (dialogueRunner != null)
        {
            Debug.Log("DialogueRunner найден");
        }
        else
        {
            Debug.Log("DialogueRunner не найден");
        }
    }
}