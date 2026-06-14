using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsView : BaseUIView
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private AudioService audioService; 

    public override void Show()
    {
        base.Show();
        // Cập nhật thanh trượt bằng với dữ liệu thực tế
        volumeSlider.value = audioService.GetVolume();
        
        // Lắng nghe sự kiện kéo slider
        volumeSlider.onValueChanged.AddListener(audioService.SetVolume);
    }

    public override void Hide()
    {
        base.Hide();
        // Ngắt kết nối để tối ưu bộ nhớ
        volumeSlider.onValueChanged.RemoveListener(audioService.SetVolume);
    }
}
