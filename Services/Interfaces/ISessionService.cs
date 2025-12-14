namespace tpASP.Net.Services.Interfaces
{
    public interface ISessionService
    {
        void Set<T>(string key, T value);
        T? Get<T>(string key);
        void Remove(string key);
        void Clear();
        bool Exists(string key);
    }
}