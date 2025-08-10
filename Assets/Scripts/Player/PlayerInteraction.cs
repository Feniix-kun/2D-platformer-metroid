using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactDistance = 3f;

    private NpcBubble[] allNpcs;
    private NpcBubble nearbyNpc;

    private void Start()
    {
        // Кэшируем всех NPC один раз
        allNpcs = FindObjectsByType<NpcBubble>(FindObjectsSortMode.None);
    }

    private void Update()
    {
        float closestDist = interactDistance;
        NpcBubble closestNpc = null;

        foreach (var npc in allNpcs)
        {
            float dist = Vector2.Distance(transform.position, npc.transform.position);
            if (dist <= closestDist)
            {
                closestDist = dist;
                closestNpc = npc;
            }
        }

        nearbyNpc = closestNpc;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        if (nearbyNpc != null)
        {
            nearbyNpc.OnInteract();
        }
    }
}
