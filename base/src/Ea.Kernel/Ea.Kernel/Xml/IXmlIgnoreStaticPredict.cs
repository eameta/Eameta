using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 静态忽略接口方法，不需要实例值，仅根据结构来分析
    /// </summary>
    public interface IXmlIgnoreStaticPredict
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="properties"></param>
        /// <param name="currentProperty"></param>
        /// <returns></returns>
        bool Predict(Kernel kernel, XmlClass xmlClass, IEnumerable<XmlProperty> properties, XmlProperty currentProperty);
    }
}
