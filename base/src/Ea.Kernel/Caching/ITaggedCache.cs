using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Caching
{
    /// <summary>
    /// 标签式缓存接口，支持通过标签来批量失效缓存
    /// </summary>
    public interface ITaggedCache
    {
        /// <summary>
        /// 数量
        /// </summary>
        int Count
        {
            get;
        }

        /// <summary>
        /// 获取新访问者标识
        /// </summary>
        /// <returns></returns>
        int NewVisitorKey();

        /// <summary>
        /// 获取值
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        byte[] Get( string key );

        /// <summary>
        /// 设置缓存
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="tags"></param>
        void Set(string key, byte[] data, ICollection<string> tags);

        /// <summary>
        /// 移除指定标识的缓存
        /// </summary>
        /// <param name="key"></param>
        void Remove( string key );

        /// <summary>
        /// 移除指定标签的缓存
        /// </summary>
        /// <param name="tag"></param>
        void RemoveByTag( string tag );

        /// <summary>
        /// 获取N个最近缓存项
        /// </summary>
        /// <returns></returns>
        IEnumerable<CacheItemInfo> GetLatestN();

        /// <summary>
        /// 获取缓存总大小
        /// </summary>
        /// <returns></returns>
        int Size();

        /// <summary>
        /// 清空缓存
        /// </summary>
        void Clear();
    }
}
