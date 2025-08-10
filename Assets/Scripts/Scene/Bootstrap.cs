using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log(SceneToLoadHolder.isLoadGame);
        if (SceneToLoadHolder.isLoadGame)
        {
            GameManager.Instance.SetIsStartGame(false);
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneToLoadHolder.isLoadGame = false;
        }
        SceneManager.LoadScene(SceneToLoadHolder.SceneName, LoadSceneMode.Additive);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        PlayerDataTransfer.Instance.LoadPlayerData();
    }
}
