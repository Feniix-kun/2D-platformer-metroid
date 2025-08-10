using System;
using UnityEngine;

[Serializable]
public class Quest
{
    public string questId;
    public string title;
    public string description;
    public bool isCompleted;
    public string targetTag;
    public int targetCount;
    [HideInInspector] public int currentCount;
}