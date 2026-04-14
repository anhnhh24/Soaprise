using StackExchange.Redis;

namespace Application.Redis
{
    public class RedisService : IRedisService
    {
        private readonly StackExchange.Redis.IDatabase _db;
        private readonly bool _isConnected;

        public RedisService(IConnectionMultiplexer redis)
        {
            if (redis != null && redis.IsConnected)
            {
                _db = redis.GetDatabase();
                _isConnected = true;
                Console.WriteLine("Redis service initialized successfully");
            }
            else
            {
                _db = null;
                _isConnected = false;
                Console.WriteLine("Redis service initialized with null connection - caching disabled");
            }
        }

        public async Task<string> Get(string key)
        {
            if (!_isConnected || _db == null)
            {
                Console.WriteLine($"Redis not available - skipping GET for key: {key}");
                return null;
            }

            try
            {
                Console.WriteLine($"Redis GET attempt for key: '{key}'");
                var result = await _db.StringGetAsync(key);
                
                if (result.IsNull)
                {
                    Console.WriteLine($"Redis GET - key not found: '{key}'");
                    return null;
                }
                
                Console.WriteLine($"Redis GET success for key: '{key}', value length: {result.ToString().Length}");
                return result.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis GET error for key '{key}': {ex.Message}");
                return null;
            }
        }

        public async Task Remove(string key)
        {
            if (!_isConnected || _db == null)
            {
                Console.WriteLine($"Redis not available - skipping REMOVE for key: {key}");
                return;
            }

            try
            {
                await _db.KeyDeleteAsync(key);
                Console.WriteLine($"Redis REMOVE success for key: '{key}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis REMOVE error for key '{key}': {ex.Message}");
            }
        }

        public async Task Set(string key, string value, TimeSpan? expiry = null)
        {
            if (!_isConnected || _db == null)
            {
                Console.WriteLine($"Redis not available - skipping SET for key: {key}");
                return;
            }

            try
            {
                await _db.StringSetAsync(key, value, expiry);
                Console.WriteLine($"Redis SET success for key: '{key}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis SET error for key '{key}': {ex.Message}");
            }
        }
    }
}
