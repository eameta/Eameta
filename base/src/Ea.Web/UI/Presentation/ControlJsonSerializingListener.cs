using Ea.Json;
using Ea.Xml;
using System;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ControlJsonSerializingListener : AbstractJsonSerializingListener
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
        /// <param name="json"></param>
        /// <param name="instance"></param>
        public override void CustomSerialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonObject json, object instance)
        {
            JsonDictionary jsonD = json.As<JsonDictionary>();

            Control control = instance as Control;
            if (control != null)
            {
                // 动态布局，不继续序列化子控件
                if (control.DynamicPresence != Comb.Empty)
                {
                    jsonD.Add(nameof(Control.DesignId), Plain.Serialize(control.DesignId));
                    if (!string.IsNullOrEmpty(control.DesignTitle))
                    {
                        jsonD.Add(nameof(Control.DesignTitle), control.DesignTitle);
                    }
                    jsonD.Add(nameof(Control.DynamicPresence), control.DynamicPresence);
                    xmlClass.WriteTypeId(serializer, jsonD);
                    return;
                }

                // 引用布局，不继续序列化子控件
                if (control.ReferencingPresenceKey != null)
                {
                    jsonD.Add(nameof(Control.DesignId), Plain.Serialize(control.DesignId));
                    if (!string.IsNullOrEmpty(control.DesignTitle))
                    {
                        jsonD.Add(nameof(Control.DesignTitle), control.DesignTitle);
                    }
                    jsonD.Add(nameof(Control.ReferencingPresenceKey), kernel.Plain.Serialize(control.ReferencingPresenceKey));
                    xmlClass.WriteTypeId(serializer, jsonD);
                    return;
                }
            }

            xmlClass.Serialize(kernel, serializer, jsonD, instance);
        }
    }
}