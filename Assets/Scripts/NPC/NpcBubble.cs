using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

public class NpcBubble : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject bubble;
    [SerializeField] private float showDistance = 3f;
    [SerializeField] private PlayerMovement playerMovement;

    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private string nodeName;

    [SerializeField] private MonoBehaviour movementController;
    private IMovementPause pauseable;
    private bool isPlayerClose = false;

    //private void Start()
    //{
    //    if (dialogueRunner == null)
    //    {
    //        Debug.LogError("DialogueRunner не задан! Назначьте его в инспекторе", this);
    //        return;
    //    }
    //    dialogueRunner.onDialogueStart.AddListener(OnDialogueStarted);
    //    dialogueRunner.onDialogueComplete.AddListener(OnDialogueEnded);
    //}

    private void Awake()
    {
        pauseable = movementController as IMovementPause;
    }

    private void Update()
    {
        if (player == null || bubble == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        isPlayerClose = distance <= showDistance;

        bubble.SetActive(isPlayerClose);
    }

    public void OnInteract()
    {
        if (!isPlayerClose) return;
        if (dialogueRunner != null && !dialogueRunner.IsDialogueRunning)
        {
            dialogueRunner.onDialogueStart.AddListener(OnDialogueStarted);
            dialogueRunner.onDialogueComplete.AddListener(OnDialogueEnded);
            dialogueRunner.StartDialogue(nodeName);
        }
    }

    void OnDialogueStarted()
    {
        playerMovement.SetIsDialogue(true);
        pauseable?.SetIsDialogue(true);
    }

    void OnDialogueEnded()
    {
        playerMovement.SetIsDialogue(false);
        pauseable?.SetIsDialogue(false);
        dialogueRunner.onDialogueStart.RemoveListener(OnDialogueStarted);
        dialogueRunner.onDialogueComplete.RemoveListener(OnDialogueEnded);
    }

    private void OnDestroy()
    {
        if (dialogueRunner != null)
        {
            dialogueRunner.onDialogueStart.RemoveListener(OnDialogueStarted);
            dialogueRunner.onDialogueComplete.RemoveListener(OnDialogueEnded);
        }
    }
}
