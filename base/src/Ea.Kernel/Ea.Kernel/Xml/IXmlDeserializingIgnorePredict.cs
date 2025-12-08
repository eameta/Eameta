using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 反序列化时跳过某些属性
    /// </summary>
    public interface IXmlDeserializingIgnorePredict
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="xmlProperty"></param>
        /// <returns></returns>
        bool Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty);
    }
}
