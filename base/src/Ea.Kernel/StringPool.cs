using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 字符串缓冲池，减少重复内存占用
    /// </summary>
    public static class StringPool
    {
        private static readonly ConcurrentDictionary<string, string> _pool = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Intern(string value)
        {
            if (value == null) return null!;
            return _pool.GetOrAdd(value, s => s);
        }
    }
}
