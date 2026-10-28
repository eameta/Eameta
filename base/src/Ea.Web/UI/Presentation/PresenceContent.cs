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
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml;
using Ea.Json;
using Ea.Meta;
using Ea.Web.Properties;
using Ea.Xml;
using XmlException = Ea.Xml.XmlException;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("4ad77403-4c7c-456f-ad91-6fe4560af575")] //0374d74a7c4c6f45ad916fe4560af575
    public sealed class PresenceContent : IXmlSerialization, ISecondaryMetaModelEnumerable, IXmlIgnoreDynamic
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Control root;
        private string rootXml;
        private Dictionary<Comb, Control> designIdMap;
        // 动态生成布局时的控件设计Id与控件本身的映射，用于某些需要支持跨页面获取对象的场景，比如：新增链接上的装填
        private Dictionary<Comb, Control> dynamicDesignIdMap;
        private Presence presence;

        /// <summary>
        /// 
        /// </summary>
        public PresenceContent()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="presence"></param>
        internal PresenceContent(Presence presence)
        {
            this.presence = presence;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="root"></param>
        public PresenceContent(Kernel kernel, Control root)
        {
            InnerSetRoot(kernel, root);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Presence Presence
        {
            get { return presence; }
            internal set
            {
                presence = value;
                if (value != null)
                {
                    foreach(Control control in DesignIdMap.Values)
                    {
                        control.DeclearingPresence = value;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get { return root == null; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Control Root
        {
            get { return root; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string RootXml
        {
            get { return rootXml; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="control"></param>
        public void SetRoot(Kernel kernel, Control control)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(control), control);
            InnerSetRoot(kernel, control);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xml"></param>
        public void SetRoot(Kernel kernel, string xml)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckEmpty(nameof(xml), xml);
            Control control = XmlUtil.Deserialize<Control>(kernel, xml);
            InnerSetRoot(kernel, control);
        }

        /// <summary>
        /// 确认控件树中没有循环引用（同一实例不能出现在自己或自己的下级中）。
        /// 采用显式栈迭代遍历，避免在检测到环之前自己先递归到栈溢出。
        /// </summary>
        /// <param name="root">控件树根</param>
        private static void EnsureTreeIsAcyclic(Control root)
        {
            if (root == null)
            {
                return;
            }

            Stack<Control> stack = new Stack<Control>();
            // 按引用比较：控件若将来重写 Equals，也不会把不同实例误判为同一个
            HashSet<Control> visited = new HashSet<Control>(ReferenceEqualityComparer.Instance);
            stack.Push(root);
            while (stack.Count > 0)
            {
                Control current = stack.Pop();
                // 同一实例在树上出现两次（含自己是自己的下级），说明已经形成循环引用
                if (!visited.Add(current))
                {
                    throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Control_InvalidInsert, current.GetType().Name, current.GetType().Name));
                }

                foreach (Control child in current.Controls)
                {
                    stack.Push(child);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="control"></param>
        private void InnerSetRoot(Kernel kernel, Control control)
        {
            // 控件树一旦有循环引用，下面的遍历与序列化都会无限递归（栈溢出无法捕获），必须先拦下
            EnsureTreeIsAcyclic(control);

            designIdMap = new Dictionary<Comb, Control>();
            dynamicDesignIdMap = new();
            XmlClass.Recursive(kernel, control, delegate(Kernel k, XmlClass xmlClass, object instance)
                                                                {
                                                                    Control c = instance as Control;
                                                                    if (c == null)
                                                                    {
                                                                        return false;
                                                                    }

                                                                    if (c != null && c.DesignId != Comb.Empty)
                                                                    {
                                                                        if (designIdMap.ContainsKey(c.DesignId))
                                                                        {
                                                                            throw new PresenceException($"{c.GetType()}({c.DesignId})重复");
                                                                        }
                                                                        designIdMap.Add(c.DesignId, c);
                                                                        if (Presence != null)
                                                                        {
                                                                            c.DeclearingPresence = Presence;
                                                                        }
                                                                        if (c.HasDynamicPresence)
                                                                        {
                                                                            // TODO: 考虑提前把动态布局生成并注册控件，比如：新增链接装填需要取新增链接控件
                                                                        }
                                                                    }
                                                                    // 采用自定义控件或动态布局，不再向下遍历控件
                                                                    return c.ReferencingPresenceKey == null && c.DynamicPresence.IsEmpty;
                                                                });
            root = control;
            rootXml = new XmlSerializer(XmlClass.GetPool(kernel), new ControlXmlSerializingListener()).Serialize(kernel, root);
        }

        /// <summary>
        /// 控件树上所有控件的DesignId和控件映射，方便快速查找下级控件
        /// </summary>
        private Dictionary<Comb, Control> DesignIdMap
        {
            get { return designIdMap ??= new Dictionary<Comb, Control>(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="designId"></param>
        /// <returns></returns>
        public Control Get(Comb designId)
        {
            if (dynamicDesignIdMap.Count == 0)
            {
                return DesignIdMap[designId];
            }
            else
            {
                if (dynamicDesignIdMap.TryGetValue(designId, out Control control))
                {
                    return control;
                }
                return DesignIdMap[designId];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        public void EnsureDynamic(Control control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);
            if (!dynamicDesignIdMap.ContainsKey(control.DesignId))
            {
                dynamicDesignIdMap[control.DesignId] = control;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            if (root != null)
            {
                root.InternalInitialize(runningContext);
            }
        }

        #region IXmlSerialization

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        void IXmlSerialization.Serialize(Kernel kernel, XmlSerializer serializer, XmlClass xmlClass, XmlWriter writer, string tagName, object instance)
        {
            if (root == null)
            {
                return;
            }

            writer.WriteStartElement(tagName ?? xmlClass.Type.Name);
            writer.WriteAttributeString(XmlClass.PROPERTY_TYPE_ID, Plain.Serialize(xmlClass.Id));

            new XmlSerializer(serializer.ClassPool, new ControlXmlSerializingListener()).Serialize(kernel, writer, root);

            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="reader"></param>
        /// <param name="instance"></param>
        void IXmlSerialization.Deserialize(Kernel kernel, XmlDeserializer deserializer, XmlClass xmlClass, XmlReader reader, object instance)
        {
            bool isEmptyElement = reader.IsEmptyElement;
            if (isEmptyElement)
            {
                return;
            }

            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.EndElement)
                {
                    break;
                }

                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                try
                {
                    ((PresenceContent) instance).InnerSetRoot(kernel, (Control) new XmlDeserializer(deserializer.ClassPool, deserializer.Options, deserializer.Listener).Deserialize(kernel, reader));
                }
                catch (Exception ex)
                {
                    string errorMessage = Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_PresenceContent_DeserializeError, typeof (PresenceContent), nameof(Root));
                    Logger.Error(errorMessage, ex);
                    if (deserializer.Options.SkipError)
                    {
                        deserializer.RegisterException(new XmlException(errorMessage, ex));
                        XmlClass.SkipNode(reader);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="xmlClass"></param>
        /// <param name="target"></param>
        void IXmlSerialization.Clone(Kernel kernel, XmlCloner cloner, XmlClass xmlClass, object target)
        {
            if (root == null)
            {
                return;
            }

            ((PresenceContent) target).InnerSetRoot(kernel, (Control) cloner.Clone(kernel, root));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        /// <param name="value"></param>
        void IXmlSerialization.Serialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonNode json, object value)
        {
            if (root == null)
            {
                return;
            }

            JsonObject rootJson = new JsonObject();
            json.AsObject().Add(nameof(Root), rootJson);
            new JsonSerializer(serializer.ClassPool, serializer.IgnoreTypeId, new ControlJsonSerializingListener()).Serialize(kernel, rootJson, root);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        void IXmlSerialization.Deserialize(Kernel kernel, JsonDeserializer deserializer, XmlClass xmlClass, JsonNode json)
        {
            JsonObject rootJson;
            if (!json.AsObject().TryGet(nameof(Root), out rootJson))
            {
                return;
            }

            designIdMap = new Dictionary<Comb, Control>();
            InnerSetRoot(kernel, (Control) new JsonDeserializer(deserializer.ClassPool).Deserialize(kernel, rootJson));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        void IXmlSerialization.FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
        }

        #endregion

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Comb designId = Plain.DeserializeComb(index);
            Control control;
            if (DesignIdMap.TryGetValue(designId, out control))
            {
                DesignIdMap.Remove(designId);
                control.Parent.Controls.Remove(control);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return DesignIdMap.Values.GetEnumerator();
        }

        #endregion

        #region IXmlIgnoreDynamic.IsXmlIgnore

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty;
        }

        #endregion
    }
}