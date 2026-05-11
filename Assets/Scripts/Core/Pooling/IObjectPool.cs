namespace BattleFramework.Core.Pooling
{
    public interface IObjectPool<T> where T : class
    {
        T Get();
        void Release(T item);
        int CountInactive { get; }
    }
}
