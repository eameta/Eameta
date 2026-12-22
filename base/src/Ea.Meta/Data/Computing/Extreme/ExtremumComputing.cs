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
using Ea.Data.Filling;
using Ea.Data.Triggering;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 极值联动
    /// </summary>
    /// <remarks>
    /// 计算日期时间和数值的最大值、最小值
    /// </remarks>
    [XmlSerializable]
    [GuidAttribute("7e697e03-9d8e-443a-b87b-df9b1b622421")] //037e697e8e9d3a44b87bdf9b1b622421
    public sealed class ExtremumComputing: BentityComputing
    {
        private JoinBfield<AbstractDateTimeBfield> sourceDateTimeBfield;
        private ExtremumMatchItemCollection matchItems;
        private ExtremumItemCollection items;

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
        public ExtremumMissingTargetTreatment MissingTargetTreatment { get; set; } = ExtremumMissingTargetTreatment.Abort;

        /// <summary>
        /// 
        /// </summary>
        public ExtremumMatchItemCollection MatchItems => matchItems ??= new ExtremumMatchItemCollection(this);

        /// <summary>
        /// 
        /// </summary>
        public ExtremumItemCollection Items => items ??= new ExtremumItemCollection(this);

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
            foreach (ExtremumMatchItem matchItem in MatchItems)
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
            foreach (ExtremumItem extremumItem in Items)
            {
                bfields.Add(new Duality<Bfield, MetaModelKey>(extremumItem.TargetBfield, MetaUtil.BuildKey(extremumItem)));

                // 补充装填的目标字段同样由联动模型写入
                foreach (BentityFillingItem fillingItem in extremumItem.Filling.Items)
                {
                    if (fillingItem is AbstractAnyToBfieldFillingItem anyToBfieldFillingItem
                        && anyToBfieldFillingItem.TargetBfield is AbstractFieldBfield fillingTargetBfield
                        && fillingTargetBfield.EntityField != null)
                    {
                        bfields.Add(new Duality<Bfield, MetaModelKey>(fillingTargetBfield, MetaUtil.BuildKey(extremumItem)));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!String.IsNullOrEmpty(SourceDateTimeBfieldName))
            {
                // 时间基准变化不影响触发，所以不需要侦听
                sourceDateTimeBfield = JoinBfield<AbstractDateTimeBfield>.Create(runningContext, SourceEntityName, SourceDateTimeBfieldName);
            }

            foreach (ExtremumMatchItem matchItem in MatchItems)
            {
                matchItem.Initialize(runningContext);
                matchItem.SourceBfield.AddTo(SourceListenFields);
            }

            foreach (ExtremumItem item in Items)
            {
                item.Initialize(runningContext);
                SourceListenFields.AddRange(item.SourceListenFields);

                // 补充装填依赖的来源字段也要侦听（如业务员、订单Id被修改时需重新装填）
                if (item.Filling.DefaultSourceFieldBits != null)
                {
                    SourceListenFields.Merge(item.Filling.DefaultSourceFieldBits);
                }
            }

            if (SourceListenFields.HasNoRoot)
            {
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
            triggers.Add(new ExtremumComputingTrigger(templateId.Xor(DataStatus.New), DataStatus.New, this, null));
            // 删除
            triggers.Add(new ExtremumComputingTrigger(templateId.Xor(DataStatus.Deleting), DataStatus.Deleting, this, null));

            // 修改
            Comb existingTemplateId = templateId.Xor(DataStatus.Existing);
            foreach (JoinEntityFieldBits joinEntityFieldBits in SourceListenFields)
            {
                Comb id = existingTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
                triggers.Add(new ExtremumComputingTrigger(id, DataStatus.Existing, this, joinEntityFieldBits));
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
            foreach (AbstractFieldBfield bfield in SourceBentity.GetFields<AbstractFieldBfield>())
            {
                if (bfield.IsDateTimeBfield() || bfield is AbstractNumericBfield)
                {
                    Expression expression = new VariableExpression(new VariableName(SourceSourcePrefix, null, bfield.EntityFieldName));
                    string displayName = $"{bfield.DisplayName.Get(runningContext)} {bfield.GetFullName()}";
                    expressions.Add(new DisplayNamedExpressions()
                    {
                        DisplayName = displayName,
                        Expressions = new Expression[] { expression }
                    });
                }
            }
            return expressions;
        }

        /// <summary>
        /// 重新求指定目标数据的极值联动
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        /// <param name="excludeSourceId"></param>
        internal void Recompute(IRunningContext runningContext, Edata target, Comb excludeSourceId)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(TargetSourcePrefix, target);
            ExpressionResource.Queriables.Set(SourceSourcePrefix);

            // 查询出来源数据数据并聚合出极值
            ICriteria criteria = CreateSourceCriteria(runningContext, expressionContext, excludeSourceId);

            foreach (ExtremumItem item in Items)
            {
                if (item.Direction)
                {
                    criteria.AddSelect(new MaxExpression(item.SourceExpression));
                }
                else
                {
                    criteria.AddSelect(new MinExpression(item.SourceExpression));
                }
            }

            SimpleTable results = criteria.GetSimpleTable();
            if (results.Rows.Count > 0)
            {
                int index = 0;
                SimpleTableRow row = results.Rows[0];
                foreach (ExtremumItem item in Items)
                {
                    EntityField targetFiled = item.TargetBfield.EntityField;
                    object value = row[index++];
                    target[targetFiled.Name] = value;
                }
            }

            // 补充装填：用产生极值的那条来源数据装填目标数据的其它字段
            foreach (ExtremumItem item in Items)
            {
                if (item.Filling.IsEmpty)
                {
                    continue;
                }

                Edata extremumSource = null;
                if (results.Rows.Count > 0)
                {
                    extremumSource = InquiryExtremumSource(runningContext, target, item, excludeSourceId);
                }
                FillByExtremumSource(runningContext, item, extremumSource, target);
            }
        }

        /// <summary>
        /// 创建用于查询极值来源数据的查询接口（条件与聚合查询一致）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="excludeSourceId"></param>
        /// <returns></returns>
        private ICriteria CreateSourceCriteria(IRunningContext runningContext, ExpressionContext expressionContext, Comb excludeSourceId)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, false)
                .Add(SourceCondition, true)
                .Add(MatchItems.CreateTargetCondition(), true);
            if (!excludeSourceId.IsEmpty)
            {
                criteria.Add(VariableExpression.Ne(SourceBentity.Entity.IdFieldName, excludeSourceId));
            }
            return criteria;
        }

        /// <summary>
        /// 查询产生指定极值项极值的那条来源数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        /// <param name="item"></param>
        /// <param name="excludeSourceId"></param>
        /// <returns>找不到时返回空引用</returns>
        private Edata InquiryExtremumSource(IRunningContext runningContext, Edata target, ExtremumItem item, Comb excludeSourceId)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(TargetSourcePrefix, target);

            ICriteria criteria = CreateSourceCriteria(runningContext, expressionContext, excludeSourceId)
                .AddOrder(item.Direction ? Order.Desc(item.SourceExpression) : Order.Asc(item.SourceExpression))
                .SetMaxResults(1);
            return criteria.List().FirstOrDefault();
        }

        /// <summary>
        /// 用产生极值的来源数据装填目标数据的其它字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="item"></param>
        /// <param name="extremumSource">产生极值的来源数据，为空表示没有来源数据（此时清空装填字段）</param>
        /// <param name="target"></param>
        internal void FillByExtremumSource(IRunningContext runningContext, ExtremumItem item, Edata extremumSource, Edata target)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(item), item);
            ArgumentValidation.CheckNull(nameof(target), target);

            if (item.Filling.IsEmpty)
            {
                return;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, item.Filling.ExpressionResource);
            expressionContext.VariableSources.Set(TargetSourcePrefix, target);

            if (extremumSource == null)
            {
                // 没有极值来源数据时清空装填字段，避免残留过期的业务员、订单Id等
                item.Filling.Empty(runningContext, expressionContext, TargetSourcePrefix);
                return;
            }

            expressionContext.VariableSources.Set(SourceSourcePrefix, extremumSource);
            item.Filling.Fill(runningContext, expressionContext);
        }
    }
}
