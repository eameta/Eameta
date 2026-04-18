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
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityFillingItem : SecondaryMetaModel
    {
        private BentityFilling parent;

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityFilling Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        internal bool EvaluatePrecondition(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return Precondition == null || Precondition.Evaluate<bool>(runningContext, expressionContext);
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
        }

        #endregion

        #region 对指定来源数据表分析依赖的字段

        /// <summary>
        /// 对指定来源数据表分析依赖的字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        internal void InternalMergeSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            MergeSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            if (Precondition != null)
            {
                sourceFieldBits.Merge(EntityVariable.GetFieldBits(runningContext.Service<IEntityService>().Configurator, expressionResource, sourcePrefix, Precondition));
            }
        }

        /// <summary>
        /// 对指定来源数据表分析依赖的字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        protected virtual void MergeSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
        }

        #endregion

        #region 元模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return string.IsNullOrEmpty(ModelComment) ? base.InnerGetDesigningDisplayName(runningContext): ModelComment;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BentityFilling.Items), Id);
        }

        #endregion

        #region 收集来源数据，用于延迟装填时恢复现场

        /// <summary>
        /// 收集来源数据，用于延迟装填时恢复现场
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="results"></param>
        internal void CollectSourceValues(IRunningContext runningContext, ExpressionContext expressionContext, PlainDictionary results)
        {
            CollectSourceValuesImpl(runningContext, expressionContext, results);
        }

        /// <summary>
        /// 收集来源数据，用于延迟装填时恢复现场
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="results"></param>
        protected virtual void CollectSourceValuesImpl(IRunningContext runningContext, ExpressionContext expressionContext, PlainDictionary results)
        {
        }

        #endregion

        #region 装填

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="settings"></param>
        internal void InternalFill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings)
        {
            try
            {
                Fill(runningContext, expressionContext, targetName, settings);
            }
            catch(Exception ex)
            {
                throw new BentityFillingException($"Fail to fill item {GetType().Name} {GetDesigningDisplayName(runningContext)}.", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="settings"></param>
        protected abstract void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings);

        #endregion

        #region 清空

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        internal void InternalEmpty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName)
        {
            Empty(runningContext, expressionContext, targetName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        protected abstract void Empty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName);

        #endregion
    }
}