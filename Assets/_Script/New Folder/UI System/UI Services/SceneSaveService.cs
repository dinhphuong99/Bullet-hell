using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSaveService : MonoBehaviour
{
    private const string SAVE_KEY = "currentScenes";

    public void LoadNewScene(string sceneName)
    {
        // Reset trạng thái hệ thống CustomTime trước khi chuyển cảnh
        CustomTime.isPaused = false;
        CustomTime.isRewinding = false;
        CustomTime.Gameplay.TimeScale = 1f;
        
        // Vẫn giữ Time.timeScale của Unity ở mức 1 để tránh lỗi hệ thống
        Time.timeScale = 1f; 
        SceneManager.LoadScene(sceneName);
    }

    public void NewGame()
    {
        PlayerPrefs.SetString(SAVE_KEY, "Tutorial");
        PlayerPrefs.Save();
        LoadNewScene("Tutorial");
    }

    public void ContinueGame()
    {
        string sceneToLoad = PlayerPrefs.GetString(SAVE_KEY, "Tutorial");
        LoadNewScene(sceneToLoad);
    }

    public void SaveCurrentScene(string sceneName)
    {
        PlayerPrefs.SetString(SAVE_KEY, sceneName);
        PlayerPrefs.Save();
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}