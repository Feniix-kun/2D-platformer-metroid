using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject controlsInfo;
    [SerializeField] private GameObject statsPanel;
    [SerializeField] private UIManager managerUI;

    [SerializeField] private FadeController screenFader;
    [SerializeField] private GameObject fadePanel;
    private float fadeDuration = 1f;

    private Coroutine fadeCoroutine = null;

    private void Start()
    {
        if (screenFader == null)
        {
            screenFader = FindAnyObjectByType<FadeController>();
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (!context.performed || managerUI.isDeathPanel) return;
        if (controlsInfo.activeSelf || statsPanel.activeSelf) return;

        if (pauseMenuUI.activeSelf)
            Resume(pauseMenuUI);
        else
            Pause(pauseMenuUI);
    }

    public void OnControlsPanel(InputAction.CallbackContext context)
    {
        if (!context.performed || managerUI.isDeathPanel) return;
        if (pauseMenuUI.activeSelf || statsPanel.activeSelf) return;

        if (controlsInfo.activeSelf)
            Resume(controlsInfo);
        else
            Pause(controlsInfo);
    }

    public void OnStatsPanel(InputAction.CallbackContext context)
    {
        if (!context.performed || managerUI.isDeathPanel) return;
        if (pauseMenuUI.activeSelf || controlsInfo.activeSelf) return;

        if (statsPanel.activeSelf)
            Resume(statsPanel);
        else
            ShowStatsPanel();
    }

    public void Resume(GameObject gameObject)
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Pause(GameObject gameObject)
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowStatsPanel()
    {
        managerUI.SetPlayerStats();
        statsPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void LoadGame()
    {
        if (PlayerDataTransfer.Instance.CheckSave("saveData"))
        {
            if (fadeCoroutine == null)
            {
                fadeCoroutine = StartCoroutine(LoadGameCoutine());
            }
            //GameManager.Instance.NextSpawnID = "StartGame";
            //GameManager.Instance.SetIsStartGame(false);

            //SceneManager.sceneLoaded += OnSceneLoaded;
            //SceneManager.LoadScene("Village");
        }
    }

    private IEnumerator LoadGameCoutine()
    {
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);
            Time.timeScale = 1f;
        }
        if (screenFader != null)
            yield return StartCoroutine(screenFader.FadeOut(fadeDuration));
        GameManager.Instance.NextSpawnID = "StartGame";
        GameManager.Instance.SetIsStartGame(false);

        SceneManager.sceneLoaded += OnSceneLoaded;
        
        SceneManager.LoadScene("Village");

    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        PlayerDataTransfer.Instance.LoadPlayerData();
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}