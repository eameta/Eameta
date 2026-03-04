using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class RightItemXmlEnumerableIgnoreDynamicPredict: IXmlEnumerableIgnoreDynamicPredict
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
        bool IXmlEnumerableIgnoreDynamicPredict.Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object propertyInstance, object itemValue)
        {
            return !((RightItemRight)itemValue).Value;
        }
    }
}
