using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public string NextSpawnID = "StartGame";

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
        foreach (var marker in markers)
        {
            if (marker.spawnID.ToString() == NextSpawnID.ToString())
            {
                player.transform.position = marker.transform.position;
                break;
            }
        }

        if (FirstSpawn)
        {
            FirstSpawn = false;
            FirstDialog(player);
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
            runner.onDialogueComplete.AddListener(() =>
            {
                playerMovement.SetIsDialogue(false);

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
