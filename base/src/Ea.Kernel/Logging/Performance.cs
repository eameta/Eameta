using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 性能日志类型基类
    /// </summary>
    public abstract class Performance: IPerformance
    {
        readonly Comb id;

        /// <summary>
        /// 
        /// </summary>
        public Performance()
        {
            id = Util.GetTypeFixedId(GetType());
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetDisplayName(Kernel kernel)
        {
            return kernel.Resource.GetString(GetType()) ?? GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Comb GetId(Type type)
        {
            return Util.GetTypeFixedId(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static Comb GetId<T>() where T: IPerformance
        {
            return Util.GetTypeFixedId(typeof(T));
        }

        /// <summary>
        /// 获取管理器
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static PerformanceManager GetManager(Kernel kernel)
        {
            return PerformanceManager.GetInstance(kernel);
        }
    }
}
