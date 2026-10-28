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

using Ea.Data.Expressive;
using Ea.Data.Island;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityFilling: SecondaryMetaModel, IXmlIgnoreDynamic
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 装填目标推荐的数据项名
        /// </summary>
        public const string TARGET_ITEM_KEY = "Target";

        /// <summary>
        /// 装填目标修改前推荐的数据项名
        /// </summary>
        public const string TARGET_PREVIOUS_ITEM_KEY = "TargetPrevious";

        private BentityFillingItemCollection items;
        private Comb id;

        private JoinFieldBits defaultSourceFieldBits;
        private JoinFieldBits targetDependentFieldBits;
        private bool initialized;

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get
            {
                if (id == Comb.Empty)
                {
                    id = Comb.NewComb();
                }
                return id;
            }
            set { id = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityFillingItemCollection Items
        {
            get { return items ??= new BentityFillingItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public abstract Bentity TargetBentity { get; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public abstract string TargetSourcePrefix
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinFieldBits TargetDependentFieldBits
        {
            get { return targetDependentFieldBits; }
        }

        /// <summary>
        /// 获取默认的来源数据源前缀
        /// </summary>
        /// <value> </value>
        [XmlIgnore]
        public virtual string DefaultSourceSourcePrefix
        {
            get { return null; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinFieldBits DefaultSourceFieldBits
        {
            get { return defaultSourceFieldBits; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool IsEmpty
        {
            get { return Items.Count == 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override ExpressionResource ExpressionResource => ParentModel.ExpressionResource;

        #region 初始化

        /// <summary>
        /// 确保已初始化（未初始化则初始化，已初始化则跳过）
        /// </summary>
        /// <param name="runningContext"></param>
        public void EnsureInitialized(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (initialized)
            {
                return;
            }

            try
            {
                InnerInitialize(runningContext);
            }
            finally
            {
                initialized = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InnerInitialize(IRunningContext runningContext)
        {
            targetDependentFieldBits = new JoinFieldBits(TargetBentity.Entity);

            IEntityService entityService = runningContext.Service<IEntityService>();
            if (DefaultSourceSourcePrefix != null)
            {
                Entity defaultSourceEntity = ExpressionResource.GetBySourcePrefix(DefaultSourceSourcePrefix).GetSpec<Entity>();
                defaultSourceFieldBits = new JoinFieldBits(defaultSourceEntity);
            }

            List<Comb> errorItemIdList = new List<Comb>();
            foreach(BentityFillingItem fillingItem in Items)
            {
                try
                {
                    fillingItem.InternalInitialize(runningContext);
                }
                catch(Exception ex)
                {
                    errorItemIdList.Add(fillingItem.Id);

                    MetaModelException mme = new MetaModelException(fillingItem, String.Format("BentityFilling({0}) initialize error.", Id), ex);
                    Logger.Error(mme);
                    continue;
                }

                // 分析先决条件
                if (fillingItem.Precondition != null)
                {
                    // 装填目标依赖字段范围（注意区别于装填目标影响字段范围）
                    targetDependentFieldBits.Merge(EntityVariable.GetFieldBits(entityService.Configurator, ExpressionResource, TargetSourcePrefix, fillingItem.Precondition));
                }

                if (DefaultSourceSourcePrefix != null)
                {
                    fillingItem.InternalMergeSourceFieldBits(runningContext, defaultSourceFieldBits, ExpressionResource, DefaultSourceSourcePrefix);
                }
            }

            if (errorItemIdList.Count > 0)
            {
                foreach(Comb errorItemId in errorItemIdList)
                {
                    Items.Remove(errorItemId);
                }
            }
        }

        #endregion

        #region 对指定来源数据表分析依赖的字段

        /// <summary>
        /// 对指定来源数据表分析依赖的字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public JoinFieldBits GetSourceFieldBits(IRunningContext runningContext, string sourcePrefix)
        {
            ExpressionResource expressionResource = ExpressionResource;
            Entity entity = expressionResource.Variables.Get(sourcePrefix).GetSpec<Entity>();
            JoinFieldBits joinFieldBits = new JoinFieldBits(entity);
            foreach (BentityFillingItem fillingItem in Items)
            {
                fillingItem.InternalMergeSourceFieldBits(runningContext, joinFieldBits, expressionResource, sourcePrefix);
            }
            return joinFieldBits;
        }

        #endregion

        #region 收集来源数据

        /// <summary>
        /// 收集来源数据，用于延迟装填时恢复现场
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public PlainDictionary CollectSourceValues(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            PlainDictionary results = new PlainDictionary();
            foreach(BentityFillingItem fillingItem in Items)
            {
                fillingItem.CollectSourceValues(runningContext, expressionContext, results);
            }

            // 去掉目标
            results.Remove(TargetSourcePrefix);

            return results;
        }

        /// <summary>
        /// 收集来源数据，用于延迟装填时恢复现场
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="name"></param>
        /// <param name="results"></param>
        public static void CollectValues(IRunningContext runningContext, ExpressionContext expressionContext, string name, PlainDictionary results)
        {
            if (results.Contains(name))
            {
                return;
            }

            name = expressionContext.Resource.EnsureGetSourcePrefix(name);

            if (expressionContext.VariableSources.TryGet(runningContext, name, out IVariableSource vs))
            {
                results[name] = vs.Id;
            }
            else if (expressionContext.Parameters.TryGet(runningContext, name, out object value))
            {
                results[name] = value;
            }
        }
        #endregion

        #region 执行装填

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        public void Fill(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Fill(runningContext, expressionContext, FillingSettings.Default);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="settings"></param>
        public void Fill(IRunningContext runningContext, ExpressionContext expressionContext, FillingSettings settings)
        {
            EnsureInitialized(runningContext);

            foreach(BentityFillingItem fillingItem in Items)
            {
                if (!fillingItem.EvaluatePrecondition(runningContext, expressionContext))
                {
                    // 不符先决条件，跳过
                    continue;
                }
                fillingItem.InternalFill(runningContext, expressionContext, TargetSourcePrefix, settings);

                // 正式装填（FillingIsland=true）时确保装填结果写入数据岛；
                // 若当前无数据岛则自动创建，避免仅写入Edata内存导致后续保存命令取不到装填结果
                if (settings.FillingIsland)
                {
                    Edata target = expressionContext.VariableSources.Get<Edata>(runningContext, TargetSourcePrefix);
                    runningContext.EnsureDataIsland().Set(target.DataKey, target.Diff());
                }
            }
        }

        #endregion

        #region 执行清空

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        public void Empty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName)
        {
            foreach (BentityFillingItem fillingItem in Items)
            {
                fillingItem.InternalEmpty(runningContext, expressionContext, targetName);
            }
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (IsEmpty)
            {
                return runningContext.Resource.GetString(UsualText.Empty);
            }
            return $"{Items.Count}个装填项";
        }

        #region 分析模型的依赖情况

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            // 与目标表强依赖
            if (MetaUtil.IsSameKey(targetModel, TargetBentity) || MetaUtil.IsSameKey(targetModel, TargetBentity.Entity))
            {
                return (MetaModelDependentLevel.Strong, this);
            }

            var (level3, model3) = (MetaModelDependentLevel.None, (IMetaModel)this);
            foreach (BentityFillingItem item in Items)
            {
                var (level2, model2) = ((ISecondaryMetaModel)item).ParseDependant(runningContext, targetModel);
                if (level2 == MetaModelDependentLevel.Strong)
                {
                    return (level2, model2);
                }
                else if (level2 == MetaModelDependentLevel.Breakable)
                {
                    (level3, model3) = (level2, model2);
                }
            }

            return Max((level, model), (level3, model3));
        }

        #endregion
    }
}
