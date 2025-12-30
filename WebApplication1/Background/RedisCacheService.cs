using FreeSqlHostingUtils;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WebApplication1.Background
{
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            IgnoreNullValues = true,
            ReferenceHandler = ReferenceHandler.Preserve
        };

        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        // 基础字符串操作实现

        public void Set(string key, string value, TimeSpan? expiry = null)
        {
            try
            {
                var db = _redis.GetDatabase();
                db.StringSet(key, value, expiry);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error setting string in Redis: {ex.Message}");
            }
        }

        public string Get(string key)
        {
            try
            {
                var db = _redis.GetDatabase();
                return db.StringGet(key);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error getting string from Redis: {ex.Message}");
                return null;
            }
        }

        public bool KeyExists(string key)
        {
            try
            {
                var db = _redis.GetDatabase();
                return db.KeyExists(key);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error checking key existence in Redis: {ex.Message}");
                return false;
            }
        }

        public void Delete(string key)
        {
            try
            {
                var db = _redis.GetDatabase();
                db.KeyDelete(key);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error deleting key from Redis: {ex.Message}");
            }
        }

        public async Task SetAsync(string key, string value, TimeSpan? expiry = null)
        {
            var db = _redis.GetDatabase();
            await db.StringSetAsync(key, value, expiry);
        }

        public async Task<string> GetAsync(string key)
        {
            var db = _redis.GetDatabase();
            return await db.StringGetAsync(key);
        }

        public async Task<bool> KeyExistsAsync(string key)
        {
            var db = _redis.GetDatabase();
            return await db.KeyExistsAsync(key);
        }

        public async Task DeleteAsync(string key)
        {
            var db = _redis.GetDatabase();
            await db.KeyDeleteAsync(key);
        }

        // 泛型序列化操作实现

        public void Set<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                var json = JsonSerializer.Serialize(value, _jsonOptions);
                Set(key, json, expiry);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error setting generic value in Redis: {ex.Message}");
            }
        }

        public T Get<T>(string key)
        {
            try
            {
                var json = Get(key);
                if (json != null)
                {
                    return JsonSerializer.Deserialize<T>(json, _jsonOptions);
                }
                return default;
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error getting generic value from Redis: {ex.Message}");
                return default;
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                var db = _redis.GetDatabase();
                var json = JsonSerializer.Serialize(value, _jsonOptions);
                await db.StringSetAsync(key, json, expiry);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis缓存设置失败，键: {key}，错误: {ex.Message}");
            }
        }


        public async Task<T> GetAsync<T>(string key)
        {
            try
            {
                var db = _redis.GetDatabase();
                var value = await db.StringGetAsync(key);

                if (!value.HasValue)
                    return default;

                return JsonSerializer.Deserialize<T>(value!, _jsonOptions);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis缓存获取失败，键: {key}，错误: {ex.Message}");
                return default;
            }
        }

        // 集合操作实现

        public long ListRightPush<T>(string key, T value)
        {
            try
            {
                var db = _redis.GetDatabase();
                var json = JsonSerializer.Serialize(value, _jsonOptions);
                return db.ListRightPush(key, json);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error pushing to list in Redis: {ex.Message}");
                return 0;
            }
        }

        public IEnumerable<T> ListRange<T>(string key, long start = 0, long stop = -1)
        {
            try
            {
                var db = _redis.GetDatabase();
                var values = db.ListRange(key, start, stop);
                return values.Select(v => JsonSerializer.Deserialize<T>(v, _jsonOptions));
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error getting list range from Redis: {ex.Message}");
                return Enumerable.Empty<T>();
            }
        }

        public long ListLength(string key)
        {
            try
            {
                var db = _redis.GetDatabase();
                return db.ListLength(key);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis列表操作失败，键: {key}，错误: {ex.Message}");
                return 0;
            }
        }

        public async Task<long> ListRightPushAsync<T>(string key, T value)
        {
            try
            {
                var db = _redis.GetDatabase();
                var json = JsonSerializer.Serialize(value, _jsonOptions);
                return await db.ListRightPushAsync(key, json);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis列表操作失败，键: {key}，错误: {ex.Message}");
                return 0;
            }
        }

        public async Task<IEnumerable<T>> ListRangeAsync<T>(string key, long start = 0, long stop = -1)
        {
            try
            {
                var db = _redis.GetDatabase();
                var values = await db.ListRangeAsync(key, start, stop);

                return values.Select(v => JsonSerializer.Deserialize<T>(v!, _jsonOptions));
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis列表获取失败，键: {key}，错误: {ex.Message}");
                return Enumerable.Empty<T>();
            }
        }

        public async Task<long> ListLengthAsync(string key)
        {
            try
            {
                var db = _redis.GetDatabase();
                return await db.ListLengthAsync(key);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis列表长度获取失败，键: {key}，错误: {ex.Message}");
                return 0;
            }
        }

        // 哈希操作实现

        public void HashSet<T>(string key, string field, T value)
        {
            try
            {
                var db = _redis.GetDatabase();
                var json = JsonSerializer.Serialize(value, _jsonOptions);
                db.HashSet(key, field, json);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error setting hash field in Redis: {ex.Message}");
            }
        }

        public T HashGet<T>(string key, string field)
        {
            try
            {
                var db = _redis.GetDatabase();
                var json = db.HashGet(key, field);
                if (json.HasValue)
                {
                    return JsonSerializer.Deserialize<T>(json, _jsonOptions);
                }
                return default;
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error getting hash field from Redis: {ex.Message}");
                return default;
            }
        }

        public bool HashExists(string key, string field)
        {
            try
            {
                var db = _redis.GetDatabase();
                return db.HashExists(key, field);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error checking hash field existence in Redis: {ex.Message}");
                return false;
            }
        }

        public void DeleteHashField(string key, string field)
        {
            try
            {
                var db = _redis.GetDatabase();
                db.HashDelete(key, field);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error deleting hash field from Redis: {ex.Message}");
            }
        }

        public async Task HashSetAsync<T>(string key, string field, T value)
        {
            try
            {
                var db = _redis.GetDatabase();
                var json = JsonSerializer.Serialize(value, _jsonOptions);
                await db.HashSetAsync(key, field, json);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis哈希操作失败，键: {key}，字段: {field}，错误: {ex.Message}");
                throw;
            }
        }

        public async Task<T> HashGetAsync<T>(string key, string field)
        {
            try
            {
                var db = _redis.GetDatabase();
                var value = await db.HashGetAsync(key, field);

                if (!value.HasValue)
                    return default;

                return JsonSerializer.Deserialize<T>(value!, _jsonOptions);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis哈希获取失败，键: {key}，字段: {field}，错误: {ex.Message}");
                return default;
            }
        }

        public async Task<bool> HashExistsAsync(string key, string field)
        {
            try
            {
                var db = _redis.GetDatabase();
                return await db.HashExistsAsync(key, field);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis哈希存在检查失败，键: {key}，字段: {field}，错误: {ex.Message}");
                return false;
            }
        }

        public async Task DeleteHashFieldAsync(string key, string field)
        {
            try
            {
                var db = _redis.GetDatabase();
                await db.HashDeleteAsync(key, field);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis哈希字段删除失败，键: {key}，字段: {field}，错误: {ex.Message}");
                throw;
            }
        }


        // 分布式锁实现

        public bool LockTake(string key, string value, TimeSpan expiry)
        {
            try
            {
                var db = _redis.GetDatabase();
                return db.LockTake(key, value, expiry);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error taking lock in Redis: {ex.Message}");
                return false;
            }
        }

        public bool LockRelease(string key, string value)
        {
            try
            {
                var db = _redis.GetDatabase();
                return db.LockRelease(key, value);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Error releasing lock in Redis: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> LockTakeAsync(string key, string value, TimeSpan expiry)
        {
            try
            {
                var db = _redis.GetDatabase();
                return await db.LockTakeAsync(key, value, expiry);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis分布式锁获取失败，键: {key}，错误: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> LockReleaseAsync(string key, string value)
        {
            try
            {
                var db = _redis.GetDatabase();
                return await db.LockReleaseAsync(key, value);
            }
            catch (Exception ex)
            {
                FreeSqlControl.LocalLogger.Error($"Redis分布式锁释放失败，键: {key}，错误: {ex.Message}");
                return false;
            }
        }
    }
}
