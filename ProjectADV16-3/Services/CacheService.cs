using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectADV16_3.Services
{
    public class CacheService<T>
    {
        private readonly Dictionary<string, T> cache = new Dictionary<string, T>();

        public void Set(string key, T value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ не може бути порожнім або null.");

            cache[key] = value;
        }

        public T Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ не може бути порожнім або null.");
            if (cache.TryGetValue(key, out T value))
                return value;
            throw new KeyNotFoundException($"Ключ '{key}' не знайдено в кеші.");
        }

    }
}
