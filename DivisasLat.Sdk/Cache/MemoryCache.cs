using System;
using System.Collections.Concurrent;

namespace DivisasLat.Sdk.Cache;

internal class CacheEntry<T>
{
    public T Data { get; }
    public DateTimeOffset ExpiresAt { get; }

    public CacheEntry(T data, DateTimeOffset expiresAt)
    {
        Data = data;
        ExpiresAt = expiresAt;
    }
}

internal class MemoryCache
{
    private readonly ConcurrentDictionary<string, object> _cache = new();
    private readonly TimeSpan _defaultTtl;

    public MemoryCache(TimeSpan defaultTtl)
    {
        _defaultTtl = defaultTtl;
    }

    public void Set<T>(string key, T item)
    {
        if (_defaultTtl <= TimeSpan.Zero) return;

        var entry = new CacheEntry<T>(item, DateTimeOffset.UtcNow.Add(_defaultTtl));
        _cache[key] = entry;

        // Simple cleanup to prevent unbounded growth in long-running services
        if (_cache.Count > 1000)
        {
            var keys = _cache.Keys;
            foreach (var k in keys)
            {
                if (_cache.Count <= 500) break;
                _cache.TryRemove(k, out _);
            }
        }
    }

    public bool TryGet<T>(string key, out T? value)
    {
        value = default;
        if (_defaultTtl <= TimeSpan.Zero) return false;

        if (_cache.TryGetValue(key, out var obj) && obj is CacheEntry<T> entry)
        {
            if (entry.ExpiresAt > DateTimeOffset.UtcNow)
            {
                value = entry.Data;
                return true;
            }
            // Expired, remove it
            _cache.TryRemove(key, out _);
        }

        return false;
    }
}
