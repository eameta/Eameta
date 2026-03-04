using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public interface IXmlCloningListener
    {
        /// <summary>
        /// 是否在克隆结束后调用
        /// </summary>
        bool IsInvokeCloned { get; }

        /// <summary>
        /// 克隆结束后调用
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        void Cloned(Kernel kernel, XmlCloner cloner, object source, object target);
    }
}
