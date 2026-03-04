using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 拦截器
    /// </summary>
    public interface IInterceptor
    {
        /// <summary>
        /// 插入数据前调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns>是否执行插入</returns>
        bool OnInserting(IDao dao, InterceptorEventArgs args);

        /// <summary>
        /// 插入数据后调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        void OnInserted(IDao dao, InterceptorEventArgs args);

        /// <summary>
        /// 更新数据前调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns>是否执行插入</returns>
        bool OnUpdating(IDao dao, InterceptorEventArgs args);

        /// <summary>
        /// 更新数据后调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        void OnUpdated(IDao dao, InterceptorEventArgs args);

        /// <summary>
        /// 删除数据前调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns>是否执行插入</returns>
        bool OnDeleting(IDao dao, InterceptorEventArgs args);

        /// <summary>
        /// 删除数据后调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        void OnDeleted(IDao dao, InterceptorEventArgs args);
    }
}
