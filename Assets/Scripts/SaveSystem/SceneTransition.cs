using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private string sceneToLoad;
    [SerializeField] private float autoRunTime = 3f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private FadeController screenFader;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private GameObject fadePanel; 
    [SerializeField] private string targetSpawnID;

    private void Start()
    {
        if(screenFader == null)
        {
            screenFader = FindAnyObjectByType<FadeController>();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            StartCoroutine(HandleSceneTransition(other.gameObject));
    }

    private IEnumerator HandleSceneTransition(GameObject player)
    {
        PlayerDataTransfer.Instance.StoreDataFromPlayer();
        if(fadePanel != null)
        {
            fadePanel.SetActive(true);
        }
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (playerAttack != null)
            playerAttack.enabled = false;

        float direction = Mathf.Sign(player.transform.localScale.x);

        var rb = player.GetComponent<Rigidbody2D>();

        Coroutine fadeCoroutine = null;
        if (screenFader != null)
            fadeCoroutine = StartCoroutine(screenFader.FadeOut(fadeDuration));

        float timer = 0f;
        while (timer < autoRunTime)
        {
            rb.linearVelocity = new Vector2(runSpeed * direction, rb.linearVelocityY);
            timer += Time.deltaTime;
            yield return null;
        }

        if (fadeCoroutine != null)
            yield return fadeCoroutine;

        GameManager.Instance.NextSpawnID = targetSpawnID;
        SceneManager.LoadScene(sceneToLoad);
    }
}