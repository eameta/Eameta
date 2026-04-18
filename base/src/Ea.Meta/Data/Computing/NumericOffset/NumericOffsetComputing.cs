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
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 数据偏移计算模型
    /// </summary>
    /// <remarks>
    /// 条件、偏移匹配项和偏移项只能来自本表，仅日期等可以来自紧密关联表
    /// </remarks>
    [XmlSerializable]
    [GuidAttribute("d4d67403-4e93-47af-8a76-44b46bbbaecc")] //0374d6d4934eaf478a7644b46bbbaecc
    public sealed class NumericOffsetComputing : BentityComputing
    {
        static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private JoinBfield<AbstractDateTimeBfield> sourceDateTimeBfield;
        private NumericOffsetMatchItemCollection matchItems;
        private NumericOffsetItemCollection items;

        /// <summary>
        /// 来源日期时间字段（用于按时间回溯）
        /// </summary>
        public string SourceDateTimeBfieldName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public JoinBfield<AbstractDateTimeBfield> SourceDateTimeBfield
        {
            get { return sourceDateTimeBfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        public NumericOffsetMissingTargetTreatment MissingTargetTreatment { get; set; } = NumericOffsetMissingTargetTreatment.Abort;

        /// <summary>
        /// 
        /// </summary>
        public NumericOffsetMatchItemCollection MatchItems => matchItems ??= new NumericOffsetMatchItemCollection(this);

        /// <summary>
        /// 
        /// </summary>
        public NumericOffsetItemCollection Items
        {
            get { return items ??= new NumericOffsetItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        protected override ICriteria CreateTargetCriteriaImpl(IRunningContext runningContext, Edata source)
        {
            ICriteria criteria = base.CreateTargetCriteriaImpl(runningContext, source);
            // 加入匹配项目标条件
            criteria.Add(MatchItems.CreateTargetCondition(), true);
            return criteria;
        }

        /// <summary>
        /// 根据被侦听数据装填目标数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        public void FillTarget(IRunningContext runningContext, Edata source, Edata target)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            foreach (NumericOffsetMatchItem matchItem in MatchItems)
            {
                matchItem.FillTarget(runningContext, source, target);
            }
        }

        /// <summary>
        /// 判断指定的目标数据是否匹配（是否符合匹配条件）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        internal bool IsMatch(IRunningContext runningContext, Edata source, Edata target)
        {
            Expression targetCondition = MatchItems.CreateTargetCondition();
            if (targetCondition == null || targetCondition.IsEmpty)
            {
                return true;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(SourceSourcePrefix, source);
            return targetCondition.Evaluate<bool>(runningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfields"></param>
        protected override void AddTargetInputBfields(IRunningContext runningContext, List<Duality<Bfield, MetaModelKey>> bfields)
        {
            base.AddTargetInputBfields(runningContext, bfields);
            foreach(NumericOffsetItem offsetItem in Items)
            {
                bfields.Add(new Duality<Bfield, MetaModelKey>(offsetItem.TargetBfield, MetaUtil.BuildKey(offsetItem)));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Kernel kernel = runningContext.Kernel;

            if (!String.IsNullOrEmpty(SourceDateTimeBfieldName))
            {
                // 时间基准变化不影响触发，所以不需要侦听
                sourceDateTimeBfield = JoinBfield<AbstractDateTimeBfield>.Create(runningContext, SourceEntityName, SourceDateTimeBfieldName);
            }

            foreach(NumericOffsetMatchItem matchItem in kernel.SkipMetaError ? (IEnumerable<NumericOffsetMatchItem>)MatchItems.ToArray() : MatchItems)
            {
                try
                {
                    matchItem.Initialize(runningContext);
                    matchItem.SourceBfield.AddTo(SourceListenFields);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        MatchItems.Remove(matchItem.Id);
                        Logger.Error(matchItem, $"Fail to initialize {nameof(NumericOffsetMatchItem)}.", ex);
                        HasError = true;
                        continue;
                    }
                    throw;
                }
            }

            foreach (NumericOffsetItem item in kernel.SkipMetaError ? (IEnumerable<NumericOffsetItem>)Items.ToArray(): Items)
            {
                try
                {
                    item.Initialize(runningContext);
                    SourceListenFields.AddRange(item.SourceListenFields);
                }
                catch(Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        MatchItems.Remove(item.Id);
                        Logger.Error(item, $"Fail to initialize {nameof(NumericOffsetItem)}.", ex);
                        HasError = true;
                        continue;
                    }
                    throw;
                }
            }

            if (SourceListenFields.HasNoRoot)
            {
                // 数值偏移模型仅支持本表
                throw new EaException("Not support other entity.");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="triggers"></param>
        protected override void AddTriggers(IRunningContext runningContext, ICollection<IDataTrigger> triggers)
        {
            Comb templateId = Id;

            // 新增
            triggers.Add(new NumericOffsetComputingTrigger(templateId.Xor(DataStatus.New), DataStatus.New, this, null));
            // 删除
            triggers.Add(new NumericOffsetComputingTrigger(templateId.Xor(DataStatus.Deleting), DataStatus.Deleting, this, null));

            // 修改
            Comb existingTemplateId = templateId.Xor(DataStatus.Existing);
            foreach (JoinEntityFieldBits joinEntityFieldBits in SourceListenFields)
            {
                Comb id = existingTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
                triggers.Add(new NumericOffsetComputingTrigger(id, DataStatus.Existing, this, joinEntityFieldBits));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public List<DisplayNamedExpressions> CreateUsualOffsetExpressions(IRunningContext runningContext)
        {
            List<DisplayNamedExpressions> expressions = new List<DisplayNamedExpressions>();
            foreach(AbstractNumericBfield bfield in SourceBentity.GetFields<AbstractNumericBfield>())
            {
                Expression expression = new VariableExpression(new VariableName(SourceSourcePrefix, null, bfield.EntityFieldName));
                string displayName = $"{bfield.DisplayName.Get(runningContext)} {bfield.GetFullName()}";
                expressions.Add(new DisplayNamedExpressions()
                {
                    DisplayName = displayName,
                    Expressions = new Expression[] { expression }
                });
            }
            expressions.Add(new DisplayNamedExpressions(ValueExpression.Create(1)));
            return expressions;
        }

        /// <summary>
        /// 重新偏移指定目标数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        internal void Offset(IRunningContext runningContext, Edata target)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(TargetSourcePrefix, target);
            ExpressionResource.Queriables.Set(SourceSourcePrefix);

            // 查询出来源数据数据并聚合出合计值
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, false)
                .Add(SourceCondition, true)
                .Add(MatchItems.CreateTargetCondition(), true);

            foreach (NumericOffsetItem offsetItem in Items)
            {
                criteria.AddSelect(new SumExpression(offsetItem.OffsetExpression));
            }

            SimpleTable results = criteria.GetSimpleTable();
            if (results.Rows.Count == 0)
            {
                return;
            }

            int index = 0;
            SimpleTableRow row = results.Rows[0];
            foreach (NumericOffsetItem offsetItem in Items)
            {
                EntityField targetFiled = offsetItem.TargetBfield.EntityField;
                object value = row[index++];
                if (offsetItem.OffsetDirection)
                {
                    target[targetFiled.Name] = Eval.Add(runningContext.Kernel, target[targetFiled.Name], value);
                }
                else
                {
                    target[targetFiled.Name] = Eval.Subtract(runningContext.Kernel, target[targetFiled.Name], value);
                }
            }
        }
    }
}
