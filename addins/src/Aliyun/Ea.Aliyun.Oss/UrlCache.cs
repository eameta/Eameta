using Ea.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Aliyun.Oss;

/// <summary>
/// 
/// </summary>
internal sealed class UrlCache
{
    readonly ITaggedCache cacheImpl;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="cacheImpl"></param>
    private UrlCache(ITaggedCache cacheImpl)
    {
        this.cacheImpl = cacheImpl;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="indexId"></param>
    /// <param name="url"></param>
    /// <returns></returns>
    public bool TryGet(Comb indexId, out string url)
    {
        string key = BuildKey(indexId);
        byte[] data = cacheImpl.Get(key);
        if (data == null)
        {
            url = null;
            return false;
        }

        try
        {
            url = Encoding.UTF8.GetString(data);
            return !string.IsNullOrEmpty(url);
        }
        catch
        {
        }

        url = null;
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="indexId"></param>
    /// <param name="url"></param>
    /// <param name="expiration"></param>
    public void Set(Comb indexId, string url, TimeSpan expiration)
    {
        string key = BuildKey(indexId);
        byte[] data = Encoding.UTF8.GetBytes(url);
        cacheImpl.Set(key, data, null, expiration);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="indexId"></param>
    /// <returns></returns>
    private static string BuildKey(Comb indexId)
    {
        return $"alioss:{indexId}";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    internal static UrlCache GetInstance(Kernel kernel)
    {
        return kernel.ObjectPool.GetSingleton<UrlCache>(() => new UrlCache(kernel.DataCache));
    }
}
