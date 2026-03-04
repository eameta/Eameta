using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 简单文本型客制化基类
    /// </summary>
    public abstract class PlainStringCustom : Custom, ISerializationCustom
    {
        /// <summary>
        /// 
        /// </summary>
        protected PlainStringCustom()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="relativePath"></param>
        protected PlainStringCustom(string relativePath): base(relativePath)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="customItem"></param>
        void ISerializationCustom.Deserialize(Kernel kernel, CustomItem customItem)
        {
            Value = customItem.Content;
            Deserialize(kernel, customItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="customItem"></param>
        protected virtual void Deserialize(Kernel kernel, CustomItem customItem)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        string ISerializationCustom.Serialize(Kernel kernel)
        {
            return Serialize(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        protected virtual string Serialize(Kernel kernel)
        {
            return Value;
        }
    }
}
