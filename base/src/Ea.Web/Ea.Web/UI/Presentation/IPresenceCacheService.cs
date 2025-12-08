using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 布局缓存服务
    /// </summary>
    public interface IPresenceCacheService
    {
        /// <summary>
        /// 获取布局，不抛出异常
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        Presence NullSafeGet(IRunningContext runningContext, PresenceKey key);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        void Release(PresenceKey key);
    }
}
