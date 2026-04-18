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
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ControlXmlDeserializingListener : AbstractXmlDeserializingListener
    {
        private readonly IRunningContext runningContext;
        private readonly Presence presence;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="presence"></param>
        /// <param name="designingInformation"></param>
        public ControlXmlDeserializingListener(IRunningContext runningContext, Presence presence, DesigningInformation designingInformation)
        {
            this.runningContext = runningContext;
            this.presence = presence;
            Information = designingInformation;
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
        public DesigningInformation Information
        {
            get;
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
                // 动态布局在设计时加载，直接将动态布局以运行时的方式加载到当前布局中，并设置若干设计属性。
                // 特殊处理引用布局的情况
                // 引用布局在设计时加载，直接将引用布局以运行时的方式加载到当前布局中，并设置若干设计属性。
                if (!String.IsNullOrEmpty(reader.GetAttribute(nameof(Control.DynamicPresence)))
                    || !String.IsNullOrEmpty(reader.GetAttribute(nameof(Control.ReferencingPresenceKey))))
                {
                    xmlClass.Deserialize(kernel, deserializer, reader, deserializeStack, instance, new IgnorePredict());
                    return;
                }
            }

            if (IsInvokeObjectCreated)
            {
                ObjectCreated(kernel, deserializer, reader, deserializeStack, instance);
            }
            xmlClass.Deserialize(kernel, deserializer, reader, deserializeStack, instance);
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
            if (control == null)
            {
                return;
            }

            // 特殊处理特殊标记控件（特殊控件可以被别的控件引用）
            if (control.DesignSpecial)
            {
                Information.Set(control);
            }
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
                else
                {
                    return (Control)((ControlCollection)item).Owner;
                }
            }
            return null;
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
        public override bool IsInvokeEnumerablePropertyDeserialized
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlProperty"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        /// <param name="propertyInstance"></param>
        public override void EnumerablePropertyDeserialized(Kernel kernel, XmlDeserializer deserializer, XmlEnumerableProperty xmlProperty, XmlReader reader, Stack<object> deserializeStack, object instance, object propertyInstance)
        {
            ControlCollection controls = propertyInstance as ControlCollection;
            if (controls == null)
            {
                return;
            }

            if (!ControlXmlInformation.GetPool(kernel).Get(xmlProperty.XmlClass.Type).IsRepeatable(xmlProperty.Name))
            {
                return;
            }

            IRepeatableControl repeatableControl = (IRepeatableControl)instance;
            if (!repeatableControl.IsRepeatableControl)
            {
                return;
            }

            // 特殊处理重复式控件
            RepeatableControlsCloning cloning = new RepeatableControlsCloning(presence, controls);
            controls.Clear();
            repeatableControl.RegisterCloningHandler(xmlProperty.Name, cloning.Clone);
            if (instance is IRepeatableAdvancedControl repeatableAdvancedControl)
            {
                repeatableAdvancedControl.SetBeforeAfterAction(cloning.Before, cloning.After);
            }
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