using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private FadeController screenFader;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private GameObject fadePanel;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
        loadButton.onClick.AddListener(LoadGame);
        quitButton.onClick.AddListener(QuitGame);

        // Пока отключаем кнопку загрузки
        //loadButton.interactable = false;
        
        if (screenFader == null)
        {
            screenFader = FindAnyObjectByType<FadeController>();
        }

    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu") 
        {
            CleanUpSingletons();
        }
    }

    private void CleanUpSingletons()
    {
        var bootstrap = FindAnyObjectByType<PlayerDataTransfer>();
        if (bootstrap != null)
        {
            bootstrap.DestroySingleton();
        }

    }

    //private void StartGame()
    //{
    //    Coroutine fadeCoroutine = null;
    //    if (screenFader != null)
    //        fadeCoroutine = StartCoroutine(screenFader.FadeOut(fadeDuration));
    //    SceneToLoadHolder.SceneName = "Village";
    //    SceneManager.LoadScene("Bootstrap", LoadSceneMode.Single);
    //}

    private void StartGame()
    {
        StartCoroutine(StartGameRoutine());
    }

    private IEnumerator StartGameRoutine()
    {
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);
        }
        if (screenFader != null)
        {
            yield return StartCoroutine(screenFader.FadeOut(fadeDuration));
        }
        //GameManager.Instance.SetIsStartGame(true);
        SceneToLoadHolder.SceneName = "Village";
        SceneManager.LoadScene("Bootstrap", LoadSceneMode.Single);
    }

    private void LoadGame()
    {
        StartCoroutine(LoadGameRoutine());
    }

    private IEnumerator LoadGameRoutine()
    {
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);
        }
        if (screenFader != null)
        {
            yield return StartCoroutine(screenFader.FadeOut(fadeDuration));
        }
        SceneToLoadHolder.isLoadGame = true;
        SceneToLoadHolder.SceneName = "Village";
        SceneManager.LoadScene("Bootstrap", LoadSceneMode.Single);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Для выхода из Play Mode в редакторе
#else
        Application.Quit(); // Для билда игры
#endif
    }
}