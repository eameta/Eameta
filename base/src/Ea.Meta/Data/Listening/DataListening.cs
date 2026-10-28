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
using System.Text;
using Ea.Acting;
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Listening
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3bd67403-0bf3-48df-90dc-f03599dc0a31")] //0374d63bf30bdf4890dcf03599dc0a31
    [MetaModelRequires(typeof(Bentity))]
    public sealed class DataListening : PrimaryMetaModelWithCombIdentified, IMetaModelEasyExpressionResource, IByModule
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = $"Listening{MetaUtil.PATH_SEPARATOR}DataListening";

        private const string DIR_LISTENED = "Listened";
        private const string DIR_LISTENED_ORIGINAL = "ListenedOriginal";

        private ActionSet actionSet;

        private string listenedSourcePrefix;
        private string listenedOriginalSourcePrefix;
        private DataItemResourceMap dataItemResources;
        private ExpressionResource expressionResource;
        private Bentity bentity;
        private JoinFieldBits listenedSourceFieldBits;

        /// <summary>
        /// 数据表
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get { return bentity; }
        }

        /// <summary>
        /// 启用
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool Enable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 触发时机
        /// </summary>
        public DataTriggerStage Stage { get; set; }

        /// <summary>
        /// 是否支持新增
        /// </summary>
        public bool IsSupportNew { get; set; }

        /// <summary>
        /// 是否支持修改
        /// </summary>
        public bool IsSupportExisting { get; set; }

        /// <summary>
        /// 是否支持删除
        /// </summary>
        public bool IsSupportDeleting { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetSupportDataStatusDisplayText(IRunningContext runningContext)
        {
            List<string> displayNames = new List<string>();
            if (IsSupportNew)
            {
                displayNames.Add(runningContext.Kernel.Resource.GetString(DataStatus.New));
            }
            if (IsSupportExisting)
            {
                displayNames.Add(runningContext.Kernel.Resource.GetString(DataStatus.Existing));
            }
            if (IsSupportDeleting)
            {
                displayNames.Add(runningContext.Kernel.Resource.GetString(DataStatus.Deleting));
            }
            return CUtil.Join(displayNames, ", ");
        }

        /// <summary>
        /// 触发条件（为空表示无条件触发）
        /// </summary>
        public Expression Condition { get; set; }

        /// <summary>
        /// 侦听字段名
        /// </summary>
        public string[] ListenFieldNames { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public JoinFieldBits ListenedSourceFieldBits
        {
            get { return listenedSourceFieldBits; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetListenBfieldsDisplayName(IRunningContext runningContext)
        {
            if (ListenFieldNames == null || ListenFieldNames.Length == 0)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            HashSet<string> bfields = new HashSet<string>();
            foreach (string listenFieldName in ListenFieldNames)
            {
                Bfield bfield;
                if (Bentity.Fields.TryGetByEntityItem(listenFieldName, out bfield) && !bfields.Contains(bfield.Name))
                {
                    if (bfields.Count > 0)
                    {
                        builder.Append(",");
                    }
                    builder.Append(bfield.GetDesigningDisplayName(runningContext));
                    bfields.Add(bfield.Name);
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// 动作集
        /// </summary>
        public ActionSet ActionSet
        {
            get => actionSet ?? SetActionSet(new ActionSet());
            set => SetActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ActionSet);
            }
            actionSet = value;
            return actionSet;
        }

        /// <summary>
        /// 被侦听数据的数据源前缀
        /// </summary>
        public string ListenedSourcePrefix
        {
            get { return listenedSourcePrefix; }
        }

        /// <summary>
        /// 被侦听数据的变更前数据源前缀
        /// </summary>
        public string ListenedOriginalSourcePrefix
        {
            get { return listenedOriginalSourcePrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        /// <summary>
        /// 估值侦听约束条件表达式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public bool EvaluateCondition(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (Condition == null || Condition.IsEmpty)
            {
                return true;
            }
            return Condition.Evaluate<bool>(runningContext, expressionContext);
        }

        /// <summary>
        /// 为新增触发器时提供表达式资源
        /// （新增时无法获取模型，所以只能采用直接创建表达式资源的方式）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ExpressionResource CreateExpressionResource4New(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ExpressionResource resource = ExpressionResource.Create(runningContext);
            foreach (DataItemResource variableSource in DataItemResources)
            {
                resource.Providers.Add(new VariableExpressionResourceProvider(variableSource, null));
            }
            return resource;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        internal ExpressionContext CreateExpressionContext(IRunningContext runningContext, Edata source)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(ListenedSourcePrefix, source);
            expressionContext.VariableSources.Set(ListenedOriginalSourcePrefix, source.GetOriginal());
            return expressionContext;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source">被侦听数据</param>
        internal void Execute(IRunningContext runningContext, Edata source)
        {
            ExpressionContext expressionContext = CreateExpressionContext(runningContext, source);

            // 不符合触发条件，不执行触发器
            if (Condition != null && !Condition.Evaluate<bool>(runningContext, expressionContext))
            {
                if (Logger.IsDebugEnabled)
                {
                    Logger.DebugFormat(this, "Mismatch condition, DataListening({0}) not trigger.", ModelComment ?? Plain.Serialize(Id));
                }
                return;
            }

            if (Logger.IsDebugEnabled)
            {
                Logger.DebugFormat(this, "DataListening({0}) has triggered.", ModelComment ?? Plain.Serialize(Id));
            }

            if (ActionSet != null)
            {
                ActionSet.Execute(runningContext, expressionContext);
            }
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        private DataItemResourceMap DataItemResources
        {
            get { return dataItemResources; }
        }

        /// <summary>
        /// 初始化表达式资源，单独出来是为了确保在初始化其它属性之前，先完成表达式资源的初始化
        /// </summary>
        /// <param name="runningContext"></param>
        private void InitializeExpressionResource(IRunningContext runningContext)
        {
            dataItemResources = new ();

            DataItemResource listenedVariableSource = DataItemResource.Create<Edata>(false, Id, DIR_LISTENED, DIR_LISTENED)
                .AddSpecs(Bentity.ToSpecs())
                .AddDisplayName(delegate { return Resources.TypeRes_Ea_Data_Listening_MetaDataTrigger_ListenedVariableSource; });
            listenedSourcePrefix = listenedVariableSource.GlobalName;
            dataItemResources.Add(listenedVariableSource);

            DataItemResource listenedOriginalVariableSource = DataItemResource.Create<Edata>(false, Id, DIR_LISTENED_ORIGINAL, DIR_LISTENED_ORIGINAL)
                .AddSpecs(Bentity.ToSpecs())
                .AddDisplayName(delegate { return Resources.TypeRes_Ea_Data_Listening_DataModifyTrigger_ListenedOriginalVariableSource; });
            listenedOriginalSourcePrefix = listenedOriginalVariableSource.GlobalName;
            DataItemResources.Add(listenedOriginalVariableSource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            bentity = runningContext.Service<IBentityService>().Get(EntityName);

            expressionResource = new ExpressionResource(base.ExpressionResource);
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
            InitializeExpressionResource(runningContext);

            if (ActionSet != null)
            {
                ActionSet.Initialize(runningContext);
            }
            listenedSourceFieldBits = new JoinFieldBits(bentity.Entity);
            if (ListenFieldNames != null)
            {
                foreach (string listenFieldName in ListenFieldNames)
                {
                    try
                    {
                        listenedSourceFieldBits.Add(runningContext, listenFieldName);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(this, String.Format("DataListening initialize error, fail to add ListenFieldName: {0}.", listenFieldName), ex);
                    }
                }
            }
        }

        #endregion

        #region 模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        Comb IByModule.GetModuleId(IRunningContext runningContext)
        {
            return Bentity == null ? Module.Unknow.Id : Bentity.Module.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName, Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return ModelComment;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();

            // 侦听字段
            if (ListenFieldNames != null && ListenFieldNames.Length > 0)
            {
                builder.Append("侦听:").Append(GetListenBfieldsDisplayName(runningContext));
            }

            // 条件
            if (!Expression.IsNullOrEmpty(Condition))
            {
                if (builder.Length > 0)
                {
                    builder.Append(", ");
                }
                builder.Append("条件:")
                    .Append(Condition.GetDisplayPlain(runningContext, ExpressionResource));
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            var (level, model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            // 与侦听表强依赖
            if (MetaUtil.IsSameKey(targetModel, Bentity) || MetaUtil.IsSameKey(targetModel, Bentity.Entity))
            {
                return (MetaModelDependentLevel.Strong, this);
            }

            // 
            var (level2, model2) = (MetaModelDependentLevel.None, this);
            var (level3, model3) = (MetaModelDependentLevel.None, this);
            if (targetModel is Bfield bfield)
            {
                if (bfield.Parent.EntityName == EntityName)
                {
                    if (bfield.ContainsFields(ListenFieldNames))
                    {
                        (level2, model2) = (MetaModelDependentLevel.Breakable, this);
                    }
                }

                if (!Expression.IsNullOrEmpty(Condition) && bfield.Contains(runningContext, ExpressionResource, Condition))
                {
                    (level3, model3) = (MetaModelDependentLevel.Breakable, this);
                }
            }

            var (level4, model4) = (MetaModelDependentLevel.None, (IMetaModel)this);
            if (!ActionSet.IsEmpty)
            {
                (level4, model4) = ((ISecondaryMetaModel)ActionSet).ParseDependant(runningContext, targetModel);
            }

            return Max((level, model), (level2, model2), (level3, model3), (level4, model4));
        }

        #endregion

        #region IMetaModelEasyExpressionResource 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string globalName, out DataItemResource value)
        {
            return DataItemResources.TryGetValue(globalName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
        {
            return DataItemResources.GetEnumerator();
        }

        #endregion

        /// <summary>
        /// 创建排序器（不要保存排序器，用完即丢弃）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static IComparer<DataListening> CreateComparer(IRunningContext runningContext)
        {
            return new Comparer(runningContext);
        }

        #region 数据侦听排序器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Comparer : IComparer<DataListening>
        {
            private readonly IRunningContext runningContext;

            public Comparer(IRunningContext runningContext)
            {
                this.runningContext = runningContext;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="listening1"></param>
            /// <param name="listening2"></param>
            /// <returns></returns>
            public int Compare(DataListening listening1, DataListening listening2)
            {
                int result = String.Compare(listening1.Bentity.DisplayName.Get(runningContext), listening2.Bentity.DisplayName.Get(runningContext));
                if (result != 0)
                {
                    return result;
                }
                return String.Compare(listening1.ModelComment ?? listening1.Id.ToString(), listening2.ModelComment ?? listening2.Id.ToString());
            }
        }

        #endregion
    }
}