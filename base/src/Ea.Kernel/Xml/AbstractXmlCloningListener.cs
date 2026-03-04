using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractXmlCloningListener : IXmlCloningListener
    {
        /// <summary>
        /// 是否在克隆结束后调用
        /// </summary>
        public virtual bool IsInvokeCloned
        {
            get { return false; }
        }

        /// <summary>
        /// 克隆结束后调用
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        public virtual void Cloned(Kernel kernel, XmlCloner cloner, object source, object target)
        {
        }
    }
}
