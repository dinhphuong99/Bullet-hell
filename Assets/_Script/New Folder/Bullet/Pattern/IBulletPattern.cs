public interface IBulletPattern
{
    void Tick(BulletEmitter emitter, float deltaTime);
    void Reset();
}