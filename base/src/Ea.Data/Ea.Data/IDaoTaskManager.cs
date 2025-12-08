using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDaoTaskManager
    {
        /// <summary>
        /// 确保指定类型及标识的任务已生成，并进行处理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="creator">生成函数</param>
        /// <param name="handler">处理函数</param>
        void Ensure<T>(string key, Func<T> creator, Action<T> handler) where T : IDaoTask;
    }
}
