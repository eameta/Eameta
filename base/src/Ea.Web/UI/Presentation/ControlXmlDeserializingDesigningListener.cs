// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using System.Xml;
using Ea.Globalization;
using Ea.Web.Properties;
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ControlXmlDeserializingDesigningListener : AbstractXmlDeserializingListener
    {
        private readonly IRunningContext runningContext;
        private readonly Presence presence;
        private readonly DesigningInformation information;
        private readonly bool isDesinable;
        private readonly bool isDesigingControl;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="presence"></param>
        /// <param name="information"></param>
        /// <param name="isDesinable"></param>
        /// <param name="isDesigingControl"></param>
        public ControlXmlDeserializingDesigningListener(IRunningContext runningContext, Presence presence, DesigningInformation information, bool isDesinable = true, bool isDesigingControl = true)
        {
            this.runningContext = runningContext;
            this.presence = presence;
            this.information = information;
            this.isDesinable = isDesinable;
            this.isDesigingControl = isDesigingControl;
        }

        /// <summary>
        /// 
        /// </summary>
        public DesigningInformation Information
        {
            get { return information; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsInvokeCustomDeserializing
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsDesignable
        {
            get => isDesinable;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsDesigningControl
        {
            get => isDesigingControl;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public override void CustomDeserialize(Kernel kernel, XmlDeserializer deserializer, XmlClass xmlClass, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
            Control control = instance as Control;
            if (control != null)
            {
                // 特殊处理动态布局的情况（动态布局的优先级高于引用布局）
                // 动态布局在设计时加载时，直接将动态布局以运行时的方式加载到当前布局中，并设置若干设计属性。
                string dynamicPresenceString = reader.GetAttribute(nameof(Control.DynamicPresence));
                Comb dynamicPresence = String.IsNullOrEmpty(dynamicPresenceString) ? Comb.Empty : Plain.DeserializeComb(dynamicPresenceString);
                ControlCollection controls = deserializeStack.Count > 0 ? deserializeStack.Peek() as ControlCollection : null;
                if (dynamicPresence != Comb.Empty && controls != null)
                {
                    xmlClass.Deserialize(kernel, deserializer, reader, deserializeStack, instance, new IgnorePredict());
                    control.IsDesignable = isDesinable;
                    control.IsDesigningControl = isDesigingControl;
                    return;
                }

                // 特殊处理引用布局的情况
                // 引用布局在设计时加载时，直接将被引用的布局以运行时的方式加载到当前布局中，并设置若干设计属性。
                string referencingPresenceKeyString = reader.GetAttribute(nameof(Control.ReferencingPresenceKey));
                if (referencingPresenceKeyString != null)
                {
                    SnippetPresenceKey presenceKey = (SnippetPresenceKey)kernel.Plain.Deserialize<PresenceKey>(referencingPresenceKeyString);
                    Presence snippetPresence;
                    if (presenceKey.TryGet(runningContext, out snippetPresence))
                    {
                        // 设计期是即时展开，若正在反序列化的片段布局就是控件要引用的那个（或祖先链上已经引用过），
                        // 展开就会无限递归，必须在这里拦下；运行期的懒展开由 Control.CreateChildControls 拦。
                        if (presence != null && presence.Key != null && presence.Key.Equals(presenceKey))
                        {
                            throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_Presence_CircularReference, presenceKey, 0));
                        }
                        Control.EnsurePresenceReferenceNotCircular(control, presenceKey);

                        xmlClass.Deserialize(kernel, deserializer, reader, deserializeStack, instance, new IgnorePredict());

                        Comb originalDesigningId = control.DesignId;
                        // 注意：这里采用运行时，而非设计时加载
                        snippetPresence.DesigningLoad(runningContext, control, false, false);
                        // 恢复根控件原本的设计标识（因为加载布局的时候，设计时Id会变成引用布局根控件的设计时Id）
                        control.DesignId = originalDesigningId;
                        control.IsDesignable = isDesinable;
                        control.IsDesigningControl = isDesigingControl;

                        return;
                    }
                }
            }

            if (IsInvokeObjectCreated)
            {
                ObjectCreated(kernel, deserializer, reader, deserializeStack, instance);
            }
            xmlClass.Deserialize(kernel, deserializer, reader, deserializeStack, instance);
        }

        /// <summary>
        /// 根据反序列化栈向上查找父控件
        /// </summary>
        /// <param name="deserializeStack"></param>
        /// <returns></returns>
        private static Control GetParent(IEnumerable<object> deserializeStack)
        {
            foreach (object item in deserializeStack)
            {
                Control parent = item as Control;
                if (parent != null)
                {
                    return parent;
                }
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsInvokeInbuiltPropertiesDeserialized
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public override void InbuiltPropertiesDeserialized(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
            Control control = instance as Control;
            if(control == null)
            {
                return;
            }

            control.IsDesignable = isDesinable;
            control.IsDesigningControl = isDesigingControl;
            information.Set(control);
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsInvokeObjectCreated
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public override void ObjectCreated(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
            Control control = instance as Control;
            if (control == null)
            {
                return;
            }

            control.DeclearingPresence = presence;
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnorePredict : IXmlDeserializingIgnorePredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="xmlClass"></param>
            /// <param name="xmlProperty"></param>
            /// <returns></returns>
            public bool Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty)
            {
                return xmlProperty.DataType == typeof(ControlCollection);
            }
        }
    }
}