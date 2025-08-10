using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathUIManager : MonoBehaviour
{
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private UIManager managerUI;
    [SerializeField] private FadeController screenFader;
    [SerializeField] private GameObject fadePanel;
    private float fadeDuration = 1f;

    private Coroutine fadeCoroutine = null;

    private void Awake()
    {
        deathPanel.SetActive(false);

        loadButton.onClick.AddListener(OnLoadClicked);
        exitButton.onClick.AddListener(OnExitClicked);
    }

    private void Start()
    {
        if (screenFader == null)
        {
            screenFader = FindAnyObjectByType<FadeController>();
        }
    }

    public void ShowDeathPanel()
    {
        deathPanel.SetActive(true);
        managerUI.SetIsDeathPanel(true);
    }

    //private void OnLoadClicked()
    //{
    //    if (PlayerDataTransfer.Instance.CheckSave("saveData"))
    //    {
    //        GameManager.Instance.NextSpawnID = "StartGame";
    //        GameManager.Instance.SetIsStartGame(false);

    //        SceneManager.sceneLoaded += OnSceneLoaded;
    //        SceneManager.LoadScene("Village");
    //        managerUI.SetIsDeathPanel(false);
    //    }
    //}

    private void OnLoadClicked()
    {
        if (PlayerDataTransfer.Instance.CheckSave("saveData"))
        {
            if (fadeCoroutine == null)
            {
                fadeCoroutine = StartCoroutine(HandleLoadWithFade());
            }
        }
    }

    private IEnumerator HandleLoadWithFade()
    {
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);
        }
        GameManager.Instance.NextSpawnID = "StartGame";
        GameManager.Instance.SetIsStartGame(false);

        if (screenFader != null)
            yield return StartCoroutine(screenFader.FadeOut(fadeDuration));

        SceneManager.sceneLoaded += OnSceneLoaded;

        SceneManager.LoadScene("Village");

        managerUI.SetIsDeathPanel(false);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        PlayerDataTransfer.Instance.LoadPlayerData();
    }

    private void OnExitClicked()
    {
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }
}