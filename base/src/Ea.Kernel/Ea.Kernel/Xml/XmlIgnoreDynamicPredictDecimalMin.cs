using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 动态是根据实例值做出判断
    /// </summary>
    public sealed class XmlIgnoreDynamicPredictDecimalMin : IXmlIgnoreDynamicPredict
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
        bool IXmlIgnoreDynamicPredict.Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object instance, object propertyValue)
        {
            return (decimal) propertyValue == decimal.MinValue;
        }
    }
}
