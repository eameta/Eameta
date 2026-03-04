using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 自定义补充克隆动作
    /// </summary>
    public interface IXmlCloneable
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="source"></param>
        void Clone(Kernel kernel, XmlCloner cloner, object source);
    }
}
