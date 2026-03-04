using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CharFilterManager
    {
        private readonly Dictionary<Type, ICharFilter> filters = new Dictionary<Type, ICharFilter>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private CharFilterManager(Kernel kernel)
        {
            foreach(ICharFilter filter in kernel.Extension.SimpleClass(AddinTypes.All, typeof(ICharFilter)).CreateInstances<ICharFilter>(kernel))
            {
                filters.Add(filter.GetType(), filter);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<Type> GetAllTypes()
        {
            return filters.Keys;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public ICharFilter Get(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            try
            {
                return filters[type];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EaException(string.Format("找不到类型为“{0}”的过滤器。", type), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static CharFilterManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<CharFilterManager>(() => new CharFilterManager(kernel));
        }
    }
}
