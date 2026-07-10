using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private static bool isStarting = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Butona bağlayacağımız fonksiyon
    public void StartGameRequest()
    {
        if (isStarting) return;
        isStarting = true;
        StartCoroutine(WaitAndStartGame());
    }

    private IEnumerator WaitAndStartGame()
    {
        yield return new WaitForSeconds(3f);
        
        // Şimdilik direkt sonraki sahneye geçmesi için SaveSystem'ı aradan çıkarıp
        // PlayerPrefs'i doğrudan buraya gömdüm ki başka script hatasıyla uğraşma.
        int nextSceneIndex = PlayerPrefs.GetInt("CurrentLevelIndex", 1);
        SceneManager.LoadScene(nextSceneIndex);
        
        isStarting = false;
    }

    private void OnApplicationQuit()
    {
        SaveCurrentProgress();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveCurrentProgress();
        }
    }

    public static void SaveCurrentProgress()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex > 0)
        {
            PlayerPrefs.SetInt("CurrentLevelIndex", currentSceneIndex);
            PlayerPrefs.Save();
        }
    }
}