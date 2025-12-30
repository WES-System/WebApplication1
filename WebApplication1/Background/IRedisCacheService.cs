using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace WebApplication1.Background
{
    public interface IRedisCacheService
    {
        // 基础字符串操作
        void Set(string key, string value, TimeSpan? expiry = null);
        string Get(string key);
        bool KeyExists(string key);
        void Delete(string key);
        Task SetAsync(string key, string value, TimeSpan? expiry = null);
        Task<string> GetAsync(string key);
        Task<bool> KeyExistsAsync(string key);
        Task DeleteAsync(string key);

        // 泛型序列化操作
        void Set<T>(string key, T value, TimeSpan? expiry = null);
        T Get<T>(string key);
        Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
        Task<T> GetAsync<T>(string key);

        // 集合操作
        long ListRightPush<T>(string key, T value);
        IEnumerable<T> ListRange<T>(string key, long start = 0, long stop = -1);
        long ListLength(string key);
        Task<long> ListRightPushAsync<T>(string key, T value);
        Task<IEnumerable<T>> ListRangeAsync<T>(string key, long start = 0, long stop = -1);
        Task<long> ListLengthAsync(string key);

        // 哈希操作
        void HashSet<T>(string key, string field, T value);
        T HashGet<T>(string key, string field);
        bool HashExists(string key, string field);
        void DeleteHashField(string key, string field);
        Task HashSetAsync<T>(string key, string field, T value);
        Task<T> HashGetAsync<T>(string key, string field);
        Task<bool> HashExistsAsync(string key, string field);
        Task DeleteHashFieldAsync(string key, string field);

        // 分布式锁
        bool LockTake(string key, string value, TimeSpan expiry);
        bool LockRelease(string key, string value);
        Task<bool> LockTakeAsync(string key, string value, TimeSpan expiry);
        Task<bool> LockReleaseAsync(string key, string value);
    }
}
