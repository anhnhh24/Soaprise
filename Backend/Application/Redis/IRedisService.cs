namespace Application.Redis
{
    public interface IRedisService
    {
        Task<string> Get(string key);
        Task Set(string key, string value, TimeSpan? expiry = null);
        Task Remove(string key);
    }
}
