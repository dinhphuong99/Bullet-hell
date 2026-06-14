using System;

public static class BossPhaseEventBus
{
    // Sự kiện toàn cục phát ra String Key của Phase mới
    public static event Action<string> OnPhaseChanged;
    
    // Lưu trạng thái hiện tại để các object sinh ra muộn đọc được
    public static string CurrentPhaseId { get; private set; } = string.Empty;

    // Hàm để Boss gọi khi muốn thông báo đổi Phase
    public static void TriggerPhaseChange(string phaseId)
    {
        CurrentPhaseId = phaseId;
        OnPhaseChanged?.Invoke(phaseId);
    }

    // RẤT QUAN TRỌNG: Gọi hàm này khi khởi tạo Boss để xóa rác từ Scene cũ
    public static void Reset()
    {
        CurrentPhaseId = string.Empty;
        OnPhaseChanged = null;
    }
}