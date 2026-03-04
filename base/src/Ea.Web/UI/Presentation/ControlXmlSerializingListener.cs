using System;
using System.Xml;
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ControlXmlSerializingListener : AbstractXmlSerializingListener
    {
        /// <summary>
        /// 
        /// </summary>
        public override bool IsInvokeCustomSerializing
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        public override void CustomSerialize(Kernel kernel, XmlSerializer serializer, XmlClass xmlClass, XmlWriter writer, string tagName, object instance)
        {
            Control control = instance as Control;

            if (control != null && (control.DynamicPresence != Comb.Empty || control.ReferencingPresenceKey != null))
            {
                xmlClass.Serialize(kernel, serializer, writer, tagName, instance, new IgnoreChildrenPredict());
                /*
                writer.WriteStartElement(tagName ?? xmlClass.Type.Name);
                writer.WriteAttributeString(Control.PROPERTY_DESIGN_ID, Plain.Serialize(control.DesignId));
                if (!string.IsNullOrEmpty(control.DesignTitle))
                {
                    writer.WriteAttributeString(Control.PROPERTY_DESIGN_TITLE, control.DesignTitle);
                }

                if (control.DynamicPresence != Comb.Empty)
                {
                    // 动态布局
                    writer.WriteAttributeString(Control.PROPERTY_DYNAMIC_PRESENCE, Plain.Serialize(control.DynamicPresence));
                }
                else if (control.ReferencingPresenceKey != null)
                {
                    // 引用布局
                    writer.WriteAttributeString(Control.PROPERTY_REFERENCING_PRESENCE_KEY, kernel.Plain.Serialize(control.ReferencingPresenceKey));
                }
                else
                {
                    throw new CodeException("Not support!");
                }

                xmlClass.WriteTypeId(writer);
                writer.WriteEndElement();
                */
                return;
            }

            xmlClass.Serialize(kernel, serializer, writer, tagName, instance);
        }

        /// <summary>
        /// 忽略子控件
        /// </summary>
        private sealed class IgnoreChildrenPredict : IXmlIgnoreDynamicPredict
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
            public bool Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object instance, object propertyValue)
            {
                return xmlProperty.DataType == typeof(ControlCollection);
            }
        }
    }
}