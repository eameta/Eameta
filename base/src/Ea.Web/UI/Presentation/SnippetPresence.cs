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

using Ea.Data;
using Ea.Meta;
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(SnippetPresence))]
    [XmlSerializable]
    [GuidAttribute("48d77403-68a0-4fd5-98c0-833cec5c40b9")] //0374d748a068d54f98c0833cec5c40b9
    public sealed class SnippetPresence: Presence
    {
        private DataResourceDeclaration dataResourceDeclaration;
        private Module module;

        /// <summary>
        /// 
        /// </summary>
        public SnippetPresenceKey SnippetPresenceKey
        {
            get { return (SnippetPresenceKey)Key; }
        }

        /// <summary>
        /// 所属模块
        /// </summary>
        public Comb ModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override Module Module
        {
            get { return module; }
        }

        /// <summary>
        /// 根控件类型
        /// </summary>
        public Type RootControlType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (RootControlType == null)
            {
                return ModelComment;
            }
            return $"{runningContext.GetString(RootControlType)}/{ModelComment}";
        }

        /// <summary>
        /// 
        /// </summary>
        public DataResourceDeclaration DataResourceDeclaration
        {
            get { return dataResourceDeclaration; }
            set
            {
                dataResourceDeclaration = value;
                if (value != null)
                {
                    value.PropertyName = nameof(DataResourceDeclaration);
                    if (value.OwnerId.IsEmpty)
                    {
                        value.OwnerId = SnippetPresenceKey.Id;
                    }
                    value.SetParentMetaModel(this);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetDataResource"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, DataResource targetDataResource)
        {
            return DataResourceDeclaration.IsMatch(runningContext, targetDataResource, IsMatch);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataItemResource"></param>
        /// <param name="dataItemResourceDeclaration"></param>
        /// <returns></returns>
        private bool IsMatch(DataItemResource dataItemResource, DataItemResourceDeclaration dataItemResourceDeclaration)
        {
            if (dataItemResourceDeclaration.SpecKey == null)
            {
                return true;
            }

            foreach(object spec in dataItemResource.GetSpecs())
            {
                if (spec is MetaModelKey metaModelKey)
                {
                    if (metaModelKey.Equals(dataItemResourceDeclaration.SpecKey, false))
                    {
                        return true;
                    }
                }
                else if (spec is MetaModel metaModel)
                {
                    if (dataItemResourceDeclaration.SpecKey.Equals(MetaUtil.BuildKey(metaModel), false))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Control InternalCreateRoot(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            Control control = kernel.CreateInstance<Control>(RootControlType);
            control.DesignId = SnippetPresenceKey.Id;
            control.DeclearingSnippetPresenceKey = SnippetPresenceKey;
            return control;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void BeforeDesigningLoad(IRunningContext runningContext, Control root)
        {
            base.BeforeDesigningLoad(runningContext, root);
            root.DeclearingSnippetPresenceKey = SnippetPresenceKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        protected override void RecursiveLoadDynamicPresence(IRunningContext runningContext, Control control)
        {
            DynamicPresenceUtil.InternalRecursiveLoad(runningContext, true, control);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            if (!runningContext.Service<IModuleService>().TryGet(ModuleId, out module))
            {
                module = Module.Unknow;
            }
            if (DataResourceDeclaration == null)
            {
                DataResourceDeclaration = new DataResourceDeclaration();
            }
            base.Initialize(runningContext);
        }

        /// <summary>
        /// 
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

            // 自定义控件
            if (targetModel is SnippetPresence snippetPresence)
            {
                Control owner = null;
                Content.Root.Recursive(control =>
                {
                    // 自定义控件布局中引用了其它自定义控件
                    if (control.ReferencingPresenceKey == snippetPresence.SnippetPresenceKey)
                    {
                        owner = control;
                        return false;
                    }
                    return true;
                });
                if (owner != null)
                {
                    // 依赖由引用该自定义控件的下级控件持有
                    return (MetaModelDependentLevel.Breakable, owner);
                }
            }

            return (level, model);
        }

        #region 工具方法

        /// <summary>
        /// 尝试获取第一个符合条件的自定义控件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static IEnumerable<SnippetPresence> GetAll<T>(IRunningContext runningContext, Func<IRunningContext, SnippetPresence, bool> handler) where T : Control
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(handler), handler);
            foreach (SnippetPresenceKey snippetPresenceKey in runningContext.Service<IPresenceKeyService>().GetAll<SnippetPresenceKey>())
            {
                SnippetPresence snippetPresence = (SnippetPresence)snippetPresenceKey.Get(runningContext);
                if (snippetPresence.RootControlType == typeof(T) && handler(runningContext, snippetPresence))
                {
                    yield return snippetPresence;
                }
            }
        }

        /// <summary>
        /// 尝试获取第一个符合条件的自定义控件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static SnippetPresence NullsafeGetFirst<T>(IRunningContext runningContext, Func<IRunningContext, SnippetPresence, bool> handler) where T: Control
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(handler), handler);
            foreach (SnippetPresenceKey snippetPresenceKey in runningContext.Service<IPresenceKeyService>().GetAll<SnippetPresenceKey>())
            {
                try
                {
                    SnippetPresence snippetPresence = (SnippetPresence)snippetPresenceKey.Get(runningContext);
                    if (snippetPresence.RootControlType == typeof(T) && handler(runningContext, snippetPresence))
                    {
                        return snippetPresence;
                    }
                }
                catch
                {
                    continue;
                }
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static SnippetPresence NullsafeGetListTable(IRunningContext runningContext, string entityName)
        {
            return NullsafeGetFirst<Table>(runningContext, (rc, sp) =>
            {
                if (sp.DataResourceDeclaration.MultiItems.TryGet(typeof(Edata), string.Empty, out DataItemResourceDeclaration dird))
                {
                    IMetaModel model = MetaUtil.GetModelManager(runningContext.Kernel).Get(runningContext, dird.SpecKey);
                    if (model is Bentity bentity)
                    {
                        return bentity.EntityName == entityName;
                    }
                    else if (model is Entity entity)
                    {
                        return entity.Name == entityName;
                    }
                }
                return false;
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static SnippetPresence NullsafeGetEditSheet(IRunningContext runningContext, string entityName)
        {
            return NullsafeGetFirst<Sheet>(runningContext, (rc, sp) =>
            {
                if (sp.DataResourceDeclaration.Items.TryGet(typeof(Edata), string.Empty, out DataItemResourceDeclaration dird))
                {
                    IMetaModel model = MetaUtil.GetModelManager(runningContext.Kernel).Get(runningContext, dird.SpecKey);
                    if (model is Bentity bentity)
                    {
                        return bentity.EntityName == entityName;
                    }
                    else if (model is Entity entity)
                    {
                        return entity.Name == entityName;
                    }
                }
                return false;
            });
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="snippetPresence1"></param>
        /// <param name="snippetPresence2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, SnippetPresence snippetPresence1, SnippetPresence snippetPresence2)
        {
            int result = Module.Compare(snippetPresence1.Module, snippetPresence2.Module);
            if (result != 0)
            {
                return result;
            }

            result = string.Compare(snippetPresence1.ModelComment, snippetPresence2.ModelComment, true);
            if (result != 0)
            {
                return result;
            }

            return Comparer<Comb>.Default.Compare(snippetPresence1.SnippetPresenceKey.Id, snippetPresence2.SnippetPresenceKey.Id);
        }

    }
}
