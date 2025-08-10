using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // ID точки спавна, которую нужно использовать после загрузки сцены
    public string NextSpawnID = "StartGame";

    // Флаг первого входа, чтобы один раз запустить вводный диалог
    private bool FirstSpawn = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    //{
    //    // Находим игрока
    //    var player = FindAnyObjectByType<PlayerMovement>();
    //    if (player == null)
    //    {
    //        Debug.LogWarning("PlayerController не найден в сцене " + scene.name);
    //        return;
    //    }

    //    // Находим все маркеры SpawnPointMarker в сцене
    //    //var markers = FindObjectsOfType<SpawnPointMarker>();
    //    //var markers = Object.FindObjectsByType<SpawnPointMarker>(
    //    //    FindObjectsSortMode.None,
    //    //    includeInactive: false
    //    //);
    //    // Ищем тот, чей spawnID совпадает с нужным
    //    var markers = Object.FindObjectsByType<SpawnPointMarker>(FindObjectsInactive.Include,FindObjectsSortMode.None);
    //    foreach (var marker in markers)
    //    {
    //        if (marker.spawnID == NextSpawnID)
    //        {
    //            player.transform.position = marker.transform.position;
    //            break;
    //        }
    //    }

    //    //if (FirstSpawn)
    //    //{
    //    //    FirstSpawn = false;
    //    //    var runner = FindAnyObjectByType<DialogueRunner>();
    //    //    if (runner != null)
    //    //        runner.StartDialogue("IntroWithNPC");
    //    //}
    //}

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Bootstrap")
        {
            return;
        }
        StartCoroutine(HandleSceneLoaded());
    }

    private System.Collections.IEnumerator HandleSceneLoaded()
    {
        // Ждём 1 кадр, пока сцена полностью инициализируется
        yield return null;

        var player = FindAnyObjectByType<PlayerMovement>();
        if (player == null)
        {
            Debug.LogWarning("PlayerMovement не найден после загрузки сцены");
            yield break;
        }

        var markers = Object.FindObjectsByType<SpawnPointMarker>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );
        //Debug.Log($"[GameManager] Найдено SpawnPointMarker: {markers.Length}");
        foreach (var marker in markers)
        {
            //Debug.Log($"[GameManager] Marker ID = '{marker.spawnID}', GameObject = '{marker.gameObject.name}'");
            //string name1 = marker.spawnID;
            //string name2 = NextSpawnID;
            //Debug.Log(name1);
            //Debug.Log(name2);
            if (marker.spawnID.ToString() == NextSpawnID.ToString())
            {
                //Debug.Log("!!!!");
                player.transform.position = marker.transform.position;
                break;
            }
        }

        if (FirstSpawn)
        {
            FirstSpawn = false;
            FirstDialog(player);
            //var runner = FindAnyObjectByType<DialogueRunner>();
            //if (runner != null)
            //    runner.StartDialogue("Intro");
        }
        Time.timeScale = 1f;
    }

    private void FirstDialog(PlayerMovement player)
    {
        FirstSpawn = false;
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        playerMovement.SetIsDialogue(true);
        var runner = FindAnyObjectByType<DialogueRunner>();
        if (runner != null)
        {
            // Подписываемся на событие окончания диалога
            runner.onDialogueComplete.AddListener(() =>
            {
                playerMovement.SetIsDialogue(false);

                // И отписываемся, чтобы не было лишних вызовов
                runner.onDialogueComplete.RemoveAllListeners();
            });

            runner.StartDialogue("Intro");
        }
    }
    public void SetIsStartGame(bool isStartGame)
    {
        FirstSpawn = isStartGame;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
