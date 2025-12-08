using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public interface IXmlIgnoreDynamicPredict
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="xmlProperty"></param>
        /// <param name="instance"></param>
        /// <param name="propertyValue"></param>
        /// <returns></returns>
        bool Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object instance, object propertyValue);
    }
}
