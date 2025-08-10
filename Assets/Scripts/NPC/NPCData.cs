using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New NPC", menuName = "Game/NPC")]
public class NpsData : ScriptableObject
{
    [Header("Identity")]
    public string id;                 // уникальный ключ 
    public string displayName;        // имя для интерфейса

    [Header("Presentation")]
    public Sprite portrait;           // иконка/портрет
    public AudioClip voiceClip;       // звук приветствия или реплики

    //[Header("Dialogue")]
    //[Tooltip("Базовые строки диалога")]
    //[TextArea(2, 4)]
    //public List<string> dialogueLines = new List<string>();

    //[Header("Quests")]
    //[Tooltip("Очередь квестов, которые NPC выдаёт последовательно")]
    //public List<QuestData> questsToGive = new List<QuestData>();

    [Header("Stats")]
    public float moveSpeed = 2f;
}
