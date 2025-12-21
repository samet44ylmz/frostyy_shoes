using Microsoft.Extensions.Caching.Memory;
using MuratYilmaz.Application.Services;
using MuratYilmaz.WebUI.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuratYilmaz.WebUI.Insfracture.Services;

internal sealed class MemoryCacheService(
    IMemoryCache cache) : ICacheService
{
    public T? Get<T>(string key)
    {
        var result = cache.TryGetValue<T>(key, out var value);

        return value;
    }

    public bool Remove(string key)
    {
        cache.Remove(key);

        return true;
    }

    public void Set<T>(string key, T value, TimeSpan? expiry = null)
    {
        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiry ?? TimeSpan.FromHours(1),
        };

        cache.Set<T>(key, value, cacheEntryOptions);
    }

    public void RemoveAll()
    {
        List<string> keys = new()
        {
            "users",
            
        };
        foreach (var key in keys)
        {
            cache.Remove(key);
        }
    }
}