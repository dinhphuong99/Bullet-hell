public interface ITickable
{
    // Cập nhật logic toán học và va chạm (Chạy với dt cố định)
    void OnFixedLogicTick(float fixedDeltaTime);

    // Cập nhật hiển thị và nội suy (Chạy mỗi frame render)
    void OnVisualUpdate(float interpolationAlpha);
}
