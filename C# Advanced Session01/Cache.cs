using System;
using System.Collections.Generic;

namespace C__Advanced_Session01
{
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; }
            public DateTime ExpirationTime { get; }

            public CacheItem(TValue value, TimeSpan duration)
            {
                Value = value;
                ExpirationTime = DateTime.UtcNow.Add(duration);
            }

            public bool IsExpired => DateTime.UtcNow >= ExpirationTime;
        }

        private readonly Dictionary<TKey, CacheItem> _storage = new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan expiration)
        {
            _storage[key] = new CacheItem(value, expiration);
        }

        public TValue Get(TKey key)
        {
            if (_storage.TryGetValue(key, out CacheItem item))
            {
                if (!item.IsExpired)
                {
                    return item.Value;
                }
                _storage.Remove(key);
            }
            return default;
        }

        public bool Remove(TKey key)
        {
            return _storage.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (_storage.TryGetValue(key, out CacheItem item))
            {
                if (!item.IsExpired)
                {
                    return true;
                }
                _storage.Remove(key);
            }
            return false;
        }
    }
}