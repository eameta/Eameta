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

using Ea.Meta;
using Ea.Operational;
using Ea.Web.Data.Field;
using Ea.Web.Operational;
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 布局
    /// </summary>
    [GuidAttribute("5122a303-1e72-4777-9aaf-8bf409d8f761")] //03a32251721e77479aaf8bf409d8f761
    [MetaModelRequires(typeof(Bentity), typeof(Entity), typeof(Operation), typeof(Module))]
    public abstract class Presence: PrimaryMetaModel
    {
        /// <summary>
        /// 文本资源 - 已生成
        /// </summary>
        public const string RES_EXISTED = "Existed";
        /// <summary>
        /// 文本资源 - 待创建
        /// </summary>
        public const string RES_UNCREATED = "Uncreated";

        private PresenceContent content;

        /// <summary>
        /// 
        /// </summary>
        public PresenceKey Key
        {
            get;
            set;
        }

        /// <summary>
        /// 所属模块
        /// </summary>
        public abstract Module Module { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(ModelComment))
            {
                return base.InnerGetDesigningDisplayName(runningContext);
            }
            else
            {
                return $"{base.InnerGetDesigningDisplayName(runningContext)}（{ModelComment}）";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public PresenceContent Content
        {
            get { return content ??= new PresenceContent(this); }
            set
            {
                content = value;
                if (value != null)
                {
                    value.Presence = this;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override sealed string BuildMetaPath()
        {
            return Key.BuildMetaPath();
        }

        /// <summary>
        /// 分析布局对其它元模型的依赖情况
        /// <para>
        /// 布局对模块的依赖一律为可断开；布局中的控件对表、字段、操作的引用为强依赖，
        /// 依赖由实际引用该元模型的控件持有。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            // 所属模块（布局对模块的依赖都属于可断开）
            if (MetaUtil.IsSameKey(targetModel, Module))
            {
                return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), this);
            }

            Control root = Content.Root;
            if (root == null)
            {
                return (level, model);
            }

            // 表
            string targetEntityName = null;
            if (targetModel is Bentity targetBentity)
            {
                targetEntityName = targetBentity.EntityName;
            }
            else if (targetModel is Entity targetEntity)
            {
                targetEntityName = targetEntity.Name;
            }
            if (!string.IsNullOrEmpty(targetEntityName))
            {
                Control owner = FindReferencingControl(root, control => control is IEntityControl entityControl && entityControl.EntityName == targetEntityName);
                if (owner != null)
                {
                    // 依赖由引用了该表的控件持有
                    return (MetaModelDependentLevel.Strong, owner);
                }
            }

            // 字段（字段型控件同时也是表控件，所以对表的依赖已在上一步处理）
            if (targetModel is Bfield targetBfield)
            {
                string entityName = targetBfield.Parent?.EntityName;
                string bfieldName = targetBfield.Name;
                if (!string.IsNullOrEmpty(entityName) && !string.IsNullOrEmpty(bfieldName))
                {
                    Control owner = FindReferencingControl(root, control => control is IBfieldControl bfieldControl && bfieldControl.EntityName == entityName && bfieldControl.BfieldName == bfieldName);
                    if (owner != null)
                    {
                        // 依赖由引用了该字段的控件持有
                        return (MetaModelDependentLevel.Strong, owner);
                    }
                }
            }

            // 操作
            if (targetModel is Operation targetOperation)
            {
                Comb operationId = targetOperation.Id;
                if (!operationId.IsEmpty)
                {
                    Control owner = FindReferencingControl(root, control => control is IOperationControl operationControl && operationControl.OperationId == operationId);
                    if (owner != null)
                    {
                        // 依赖由引用了该操作的控件持有
                        return (MetaModelDependentLevel.Strong, owner);
                    }
                }
            }

            return (level, model);
        }

        /// <summary>
        /// 在布局的控件树中查找第一个引用指定元模型的控件
        /// <para>
        /// 引用片段布局的控件不再向下遍历，其下级的依赖由片段布局自己持有。
        /// </para>
        /// </summary>
        /// <param name="control"></param>
        /// <param name="matcher"></param>
        /// <returns></returns>
        private static Control FindReferencingControl(Control control, Predicate<Control> matcher)
        {
            if (matcher(control))
            {
                return control;
            }

            if (control.ReferencingPresenceKey != null)
            {
                return null;
            }

            foreach (Control child in control.Controls)
            {
                Control owner = FindReferencingControl(child, matcher);
                if (owner != null)
                {
                    return owner;
                }
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Control CreateRoot(IRunningContext runningContext)
        {
            Control control = InternalCreateRoot(runningContext);
            control.DeclearingPresence = this;
            return control;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract Control InternalCreateRoot(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public bool IsEmpty
        {
            get { return Content == null || Content.IsEmpty; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        public IList<Exception> Load(IRunningContext runningContext, Control root)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(root), root);

            root.DeclearingPresence = this;

            if (IsEmpty)
            {
                return null;
            }

            DesigningInformation information = new DesigningInformation(root);

            XmlReader reader = XmlReader.Create(new StringReader(Content.RootXml));
            Kernel kernel = runningContext.Kernel;
            ControlXmlDeserializingListener listener = new ControlXmlDeserializingListener(runningContext, this, information);
            XmlDeserializer deserializer = new XmlDeserializer(XmlClass.GetPool(kernel), null, listener);
            deserializer.Deserialize(kernel, reader, root);
            root.InternalInitialize(runningContext);
            root.LocalDesigningInformation = information;
            return deserializer.HasException ? deserializer.GetExceptions() : null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <param name="isDesignable"></param>
        /// <param name="isDesigningControl"></param>
        public DesigningInformation DesigningLoad(IRunningContext runningContext, Control root, bool isDesignable = true, bool isDesigningControl = true)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(root), root);

            root.IsDesignable = isDesignable;
            root.IsDesigningControl = isDesigningControl;
            root.DeclearingPresence = this;
            root.SetDesiningRunningContext(runningContext);
            ((PresenceCacheService)runningContext.Service<IPresenceCacheService>()).TryAdd(this);
            try
            {
                BeforeDesigningLoad(runningContext, root);

                DesigningInformation information = new DesigningInformation(root);

                if (IsEmpty)
                {
                    information.Set(root);
                    return information;
                }

                Kernel kernel = runningContext.Kernel;
                XmlReader reader = XmlReader.Create(new StringReader(Content.RootXml));
                ControlXmlDeserializingDesigningListener listener = new ControlXmlDeserializingDesigningListener(runningContext, this, information, isDesignable, isDesigningControl);
                XmlDeserializer deserializer = new XmlDeserializer(XmlClass.GetPool(kernel), null, listener);
                deserializer.Deserialize(kernel, reader, root);
                // 动态布局必须在此时加载，因为调整动态为普通布局时，需要保留动态下的布局。
                // 另外动态布局无法在反序列化时加载，因为当时控件还没有加入到控件树中，无法正确获取上下文数据资源。
                RecursiveLoadDynamicPresence(runningContext, root);
                // 然后去掉动态布局，这样可以直接设计；如果不去掉，则需要先去掉动态布局后再设计
                RecursiveClearDynamicPresence(root);

                if (deserializer.HasException)
                {
                    information.Exceptions = deserializer.GetExceptions();
                }
                root.LocalDesigningInformation = information;
                // 这里容易导致死循环，设计时调用数据资源
                root.InternalInitialize(runningContext);

                return information;
            }
            finally
            {
                runningContext.Service<IPresenceCacheService>().Release(Key);
                root.UnsetDesiningRunningContext(GetType().FullName);
            }
        }

        /// <summary>
        /// 递归加载动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        protected virtual void RecursiveLoadDynamicPresence(IRunningContext runningContext, Control control)
        {
            DynamicPresenceUtil.InternalRecursiveLoad(runningContext, true, control.Controls);
        }

        /// <summary>
        /// 递归去掉动态布局
        /// </summary>
        /// <param name="control"></param>
        private static void RecursiveClearDynamicPresence(Control control)
        {
            if (control.HasDynamicPresence)
            {
                // 动态下面可能还有动态，所以需要继续递归
                control.SetDynamicPresence(Comb.Empty);
            }

            foreach (Control child in control.Controls)
            {
                RecursiveClearDynamicPresence(child);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected virtual void BeforeDesigningLoad(IRunningContext runningContext, Control root)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            base.OnSetting(runningContext);

            // 删除缓存，以便于重新加载模型
            if (!Key.TryGet(runningContext, out _))
            {
                runningContext.Service<IPresenceCacheService>().Release(Key);
            }

            Control rootChecked = CreateRoot(runningContext);

            Presence presenceChecked = XmlUtil.Clone(runningContext.Kernel, this);
            presenceChecked.Initialize(runningContext);

            // 反序列化一次，检查可能的错误
            presenceChecked.DesigningLoad(runningContext, rootChecked);
            Content.SetRoot(runningContext.Kernel, rootChecked);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Control root = CreateRoot(runningContext);
            DesigningLoad(runningContext, root);
            Content.SetRoot(runningContext.Kernel, root);
        }

        #region 工具方法

        /// <summary>
        /// 创建页面布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responderKey"></param>
        /// <param name="providerType"></param>
        /// <param name="afterCreated"></param>
        public static void CreatePresence(IRunningContext runningContext, ResponderKey responderKey, Type providerType, Action<Control> afterCreated)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(providerType), providerType);

            Responder responder = Responder.Get(runningContext, responderKey);
            ResponderPresenceKey presenceKey = new ResponderPresenceKey(responder.Mold.Id, responder.Id);

            Presence presence;
            if (!presenceKey.TryGet(runningContext, out presence))
            {
                presence = new ResponderPresence();
                presence.Key = presenceKey;
                ((IPrimaryMetaModel)presence).Initialize(runningContext);
            }

            Control root = presence.CreateRoot(runningContext);
            presence.DesigningLoad(runningContext, root);

            IPresenceProvider provider = PresenceProviderManager.GetInstance(runningContext.Kernel).Get(providerType);
            provider.Create(runningContext, root);
            if (afterCreated != null)
            {
                afterCreated(root);
            }

            presence.Content.SetRoot(runningContext.Kernel, root);
            runningContext.Execute(MetaUtil.CreateSetCommand(presence));
        }

        #endregion
    }
}
