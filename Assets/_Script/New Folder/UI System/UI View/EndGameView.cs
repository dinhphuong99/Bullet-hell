using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndGameView : BaseUIView
{
    [SerializeField] private TextMeshProUGUI statusText;

    public void SetupAndShow(bool isVictory)
    {
        statusText.text = isVictory ? "Victory" : "Death";
        UIManager.Instance.OpenUI(this);
    }

    public override void Show()
    {
        base.Show();
        // Đóng băng đạn và quái vật
        CustomTime.isPaused = true; 
    }

    public void OnClickRestart()
    {
        CustomTime.isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}