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
        // 1. Отключаем управление
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (playerAttack != null)
            playerAttack.enabled = false;

        // 2. Получаем направление движения
        float direction = Mathf.Sign(player.transform.localScale.x);

        // 3. Получаем Rigidbody2D
        var rb = player.GetComponent<Rigidbody2D>();

        // 4. Запускаем одновременно пробежку и затемнение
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

        // 5. Дожидаемся завершения затемнения, если ещё идёт
        if (fadeCoroutine != null)
            yield return fadeCoroutine;

        // 6. Загружаем сцену
        GameManager.Instance.NextSpawnID = targetSpawnID;
        SceneManager.LoadScene(sceneToLoad);
    }
}

//using System.Collections;
//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class SceneTransition : MonoBehaviour
//{
//    [SerializeField] private PlayerMovement playerMovement;
//    [SerializeField] private PlayerAttack playerAttack;
//    [SerializeField] private string sceneToLoad;
//    [SerializeField] private float autoRunTime = 3f;
//    [SerializeField] private float runSpeed = 5f;

//    private void OnTriggerEnter2D(Collider2D other)
//    {
//        if (other.CompareTag("Player"))
//        {
//            StartCoroutine(HandleSceneTransition(other.gameObject));
//        }
//    }

//    private IEnumerator HandleSceneTransition(GameObject player)
//    {
//        PlayerDataTransfer.Instance.StoreDataFromPlayer();
//        // 1. Отключаем управление
//        //var movement = player.GetComponent<PlayerMovement>();
//        if (playerMovement != null)
//            playerMovement.enabled = false;
//        if (playerAttack != null) 
//            playerAttack.enabled = false;

//        // 2. Сохраняем данные
//        //PlayerDataTransfer.Instance.StoreDataFromPlayer();

//        // 3. Получаем направление (лево или право)
//        float direction = Mathf.Sign(player.transform.localScale.x); // -1 = влево, 1 = вправо

//        // 4. Автоматическое движение
//        var rb = player.GetComponent<Rigidbody2D>();
//        float timer = 0f;
//        while (timer < autoRunTime)
//        {
//            rb.linearVelocity = new Vector2(runSpeed * direction, rb.linearVelocityY);
//            timer += Time.deltaTime;
//            yield return null;
//        }

//        // 5. Загружаем сцену
//        SceneManager.LoadScene(sceneToLoad);
//    }
//}
