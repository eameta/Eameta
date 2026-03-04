using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public interface IXmlEnumerableIgnoreDynamicPredict
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="xmlProperty"></param>
        /// <param name="propertyInstance"></param>
        /// <param name="itemValue"></param>
        /// <returns></returns>
        bool Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object propertyInstance, object itemValue);
    }
}
