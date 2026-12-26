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
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 数值偏移联动模型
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
        [XmlIgnore]
        public override Expression TargetCondition { get => Expression.Empty; set { } }

        /// <summary>
        /// 
        /// </summary>
        public NumericOffsetMissingTargetTreatment MissingTargetTreatment { get; set; } = NumericOffsetMissingTargetTreatment.Abort;

        /// <summary>
        /// 偏移联动不允许多目标
        /// </summary>
        [XmlIgnore]
        public override bool EnableMultitarget { get => false; set { } }

        /// <summary>
        /// 获取需要强制版本检查的偏移目标字段名集合
        /// </summary>
        /// <returns>偏移目标字段名集合（没有偏移项时返回空集合）</returns>
        internal ICollection<string> GetCheckVersionFieldNames()
        {
            List<string> fieldNames = new List<string>();
            foreach (NumericOffsetItem item in Items)
            {
                if (item.TargetBfield == null || item.TargetBfield.EntityField == null)
                {
                    continue;
                }

                string fieldName = item.TargetBfield.EntityField.Name;
                if (!fieldNames.Contains(fieldName))
                {
                    fieldNames.Add(fieldName);
                }
            }

            return fieldNames;
        }

        /// <summary>
        /// 将偏移量累加到目标字段，并校验收敛后的结果是否能被目标字段精确表示
        /// </summary>
        /// <param name="target">目标数据</param>
        /// <param name="targetField">目标字段</param>
        /// <param name="offset">偏移量</param>
        internal static void ApplyOffset(Edata target, EntityField targetField, decimal offset)
        {
            decimal current = Convert.ToDecimal(target[targetField.Name]);
            decimal result = Decimal.Add(current, offset);
            object converted = Convert.ChangeType(result, targetField.DataType.NetType);
            target[targetField.Name] = converted;
            decimal actual = Convert.ToDecimal(target[targetField.Name]);
            if (actual != result)
            {
                throw new EaException(Formatter.String(
                    Resources.Ex_Ea_Data_Computing_NumericOffset_NumericOffsetComputing_OffsetPrecisionLost,
                    result, target.EntityName + "." + targetField.Name));
            }
        }

        /// <summary>
        /// 获取来源表（来源实体）修改时需要做旧值检查的字段名集合
        /// </summary>
        /// <returns>参与联动计算的来源字段名（即数值偏移侦听的来源字段）</returns>
        internal ICollection<string> GetSourceCheckVersionFieldNames()
        {
            List<string> fieldNames = new List<string>();
            if (SourceListenFields == null)
            {
                return fieldNames;
            }

            foreach (JoinEntityFieldBits joinEntityFieldBits in SourceListenFields)
            {
                foreach (EntityField field in joinEntityFieldBits.Bits.GetFields())
                {
                    if (!fieldNames.Contains(field.Name))
                    {
                        fieldNames.Add(field.Name);
                    }
                }
            }

            return fieldNames;
        }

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

            try
            {
                ValidateSourceCondition();
            }
            catch (Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    Logger.Error(this, "Fail to validate source condition.", ex);
                    HasError = true;
                }
                else
                {
                    throw;
                }
            }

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
                        Items.Remove(item.Id);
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
                EaException ex = new EaException("Not support other entity.");
                if (kernel.SkipMetaError)
                {
                    Logger.Error(this, "Fail to validate source listen fields.", ex);
                    HasError = true;
                }
                else
                {
                    throw ex;
                }
            }
        }

        /// <summary>
        /// 校验来源条件只能引用来源表本表的字段，禁止引用关联表或其它数据源字段
        /// </summary>
        private void ValidateSourceCondition()
        {
            if (Expression.IsNullOrEmpty(SourceCondition))
            {
                return;
            }

            foreach (VariableExpression variable in VariableExpression.FindAll(SourceCondition))
            {
                VariableName variableName = variable.VariableName;
                bool isSource = SourceDataItemResource != null
                    && SourceDataItemResource.IsEquals(variableName.SourcePrefix, out _);
                if (!isSource
                    || !String.IsNullOrEmpty(variableName.JoinPrefix)
                    || SourceBentity == null
                    || !SourceBentity.Entity.Fields.Contains(variableName.FieldName))
                {
                    throw new EaException(Formatter.String(
                        Resources.Ex_Ea_Data_Computing_NumericOffset_NumericOffsetComputing_SourceConditionOnlySourceEntity,
                        SourceEntityName, variableName.FullName));
                }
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
            EnsureInTransaction(runningContext, Resources.Ex_Ea_Data_Computing_NumericOffset_NumericOffsetComputing_TransactionRequired);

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
                decimal delta = value == null || value is DBNull ? 0m : Convert.ToDecimal(value);
                if (!offsetItem.OffsetDirection)
                {
                    delta = -delta;
                }
                ApplyOffset(target, targetFiled, delta);
            }
        }
    }
}
