using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuView : BaseUIView
{
    public override void Show()
    {
        base.Show();
        // Chỉ dừng kênh Gameplay thông qua flag của CustomTime
        CustomTime.isPaused = true; 
    }

    public override void Hide()
    {
        base.Hide();
        // Kích hoạt lại gameplay khi đóng menu
        CustomTime.isPaused = false; 
    }

    public void OnClickResume()
    {
        UIManager.Instance.Back(); 
    }

    public void OnClickRestart()
    {
        // Đảm bảo logic chạy lại từ đầu khi Restart
        CustomTime.isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}