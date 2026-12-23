using StackExchange.Redis;
using System;
using System.Configuration;

namespace Petronas.WebApi.Helper
{
    public class RedisHelper
    {
        private static Lazy<ConnectionMultiplexer> lazyConnection;
        private readonly string _redisPrefix;

        public static void Initialize()
        {
            if (lazyConnection != null && lazyConnection.IsValueCreated) return;

            var connString = ConfigurationManager.ConnectionStrings["redisConnectionString"].ConnectionString;
            lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
            {
                return ConnectionMultiplexer.Connect(connString);
            });
        }

        public RedisHelper(string redisPrefix = "")
        {
            _redisPrefix = redisPrefix ?? "";
        }

        public static ConnectionMultiplexer Connection => lazyConnection.Value;

        private static IDatabase GetDb() => Connection.GetDatabase();

        public void AddData(string key, string value, TimeSpan? ttl=null)
        {
            try
            {
                if (string.IsNullOrEmpty(key)) return;

                key = _redisPrefix + key;
                ttl = !ttl.HasValue ? TimeSpan.FromHours(1) : ttl.Value;
                GetDb().StringSet(key, value, ttl);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Redis Set error: " + ex.Message);
            }
        }


        public string GetData(string key)
        {
            try
            {
                if (string.IsNullOrEmpty(key)) return "";

                key = _redisPrefix + key;
                return GetDb().StringGet(key);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Redis Get error: " + ex.Message);
                return "";
            }
        }

        public bool DeleteData(string key)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(key)) return false;

                key = _redisPrefix + key;
                var isDeleted = GetDb().KeyDelete(key);
                return isDeleted;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Redis Delete error: " + ex.Message);
                return false;
            }
        }
    }
}
