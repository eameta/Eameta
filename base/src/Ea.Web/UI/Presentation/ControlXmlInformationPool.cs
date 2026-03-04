using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ControlXmlInformationPool
    {
        private readonly Dictionary<Type, ControlXmlInformation> dictionary = new Dictionary<Type, ControlXmlInformation>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal ControlXmlInformationPool(Kernel kernel)
        {
            Expression expression = ExtensionExpression.AttributeSimpleClass(typeof (Control), XmlClass.XmlSerializableAttributeType, false);
            foreach (Type controlType in kernel.Extension.Get(AddinTypes.Web, expression).Types)
            {
                dictionary.Add(controlType, new ControlXmlInformation(kernel, controlType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controlType"></param>
        /// <returns></returns>
        internal ControlXmlInformation Get(Type controlType)
        {
            Debug.Assert(controlType != null);
            return dictionary[controlType];
        }
    }
}
