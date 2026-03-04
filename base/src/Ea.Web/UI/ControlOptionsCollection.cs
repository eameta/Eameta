using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件参数集合对象，用于存放用于控制控件行为的参数，下级控件默认继承上级控件的参数值。
    /// </summary>
    public sealed class ControlOptionsCollection
    {
        private readonly ControlOptionsCollection parent;
        private readonly Dictionary<Type, object> dictionary = new Dictionary<Type, object>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal ControlOptionsCollection(ControlOptionsCollection parent)
        {
            this.parent = parent;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="options"></param>
        /// <returns></returns>
        public bool TryGet<T>(out T options)
        {
            object value;
            if (RecursiveTryGet(typeof(T), out value))
            {
                options = (T) value;
                return true;
            }

            options = default(T);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        private bool RecursiveTryGet(Type type, out object options)
        {
            if (dictionary.Count > 0)
            {
                if (dictionary.TryGetValue(type, out options))
                {
                    return true;
                }
            }

            if (parent != null)
            {
                return parent.RecursiveTryGet(type, out options);
            }
            options = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="options"></param>
        public void Set<T>(T options)
        {
            dictionary[typeof (T)] = options;
        }
    }
}
