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

using Ea.Data.Command;
using Ea.Expressive;
using System;
using System.Collections.Generic;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 参数到字段（加强版）
    /// </summary>
    public abstract class AbstractSuperExpressionToBfield : AbstractAnyToBfieldFillingItem
    {
        private string citeTargetIdentifyBfieldName;
        private string citeTargetCondition;

        private Expression expression;
        private AbstractNativeBfield citeTargetIdentifyBfield;

        /// <summary>
        /// 表达式
        /// </summary>
        public virtual Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 创建引用目标（找不到目标时）
        /// </summary>
        public bool CreateCiteTarget
        {
            get;
            set;
        }

        /// <summary>
        /// 在引用目标表中用于唯一查找的字段（不指定则采用Token）
        /// </summary>
        public string CiteTargetIdentifyBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 引用目标限制条件
        /// </summary>
        public Expression CiteTargetCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 多级数据切分文本
        /// </summary>
        public string HierarchySplitter
        {
            get;
            set;
        }

        /// <summary>
        /// 补充成员1
        /// </summary>
        public Expression Appendix1Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 补充成员2
        /// </summary>
        public Expression Appendix2Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 补充成员3
        /// </summary>
        public Expression Appendix3Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractNativeBfield CiteTargetIdentifyBfield
        {
            get { return citeTargetIdentifyBfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return String.Format("“{0}” → {1}（{2}）{3}{4}",
                                 expression,
                                 TargetBfield.GetDesigningDisplayName(runningContext),
                                 TargetBfield.Parent.GetDesigningDisplayName(runningContext),
                                 CreateCiteTarget ? "|自动创建" : String.Empty,
                                 CiteTargetIdentifyBfield != null ? "|按" + CiteTargetIdentifyBfield.DisplayName.Get(runningContext) + "查找" : String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!String.IsNullOrEmpty(citeTargetIdentifyBfieldName) && TargetBfield is AbstractSiciteBfield)
            {
                citeTargetIdentifyBfield = ((AbstractSiciteBfield)TargetBfield).TargetBentity.Fields.Get<AbstractNativeBfield>(citeTargetIdentifyBfieldName);
            }
        }

        /// <summary>
        /// 精确收集表达式读取的目标字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        protected override void CollectTargetReadFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            MergeTargetExpressionFieldNames(runningContext, fieldNames, Expression, CiteTargetCondition, Appendix1Expression, Appendix2Expression, Appendix3Expression);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="settings"></param>
        protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings)
        {
            object value = null;
            if (expression != null)
            {
                value = expression.Evaluate<object>(runningContext, expressionContext);
            }

            List<object> appendixValueList = new List<object>();
            TryAddAppendixValues(runningContext, expressionContext, appendixValueList);
            object[] appendixValues = appendixValueList.ToArray();

            Edata target = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
            if (TargetBfield is AbstractCiteBfield)
            {
                Fill(runningContext, expressionContext, target, (AbstractCiteBfield)TargetBfield, value, appendixValues);
            }
            else if (TargetBfield is IntCiteBfield)
            {
                Fill(runningContext, expressionContext, target, (IntCiteBfield)TargetBfield, value);
            }
            else if (TargetBfield is AbstractFieldBfield)
            {
                Fill(runningContext, expressionContext, target, (AbstractFieldBfield)TargetBfield, value);
            }
        }

        #region 估值补充项

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="appendixValues"></param>
        private void TryAddAppendixValues(IRunningContext runningContext, ExpressionContext expressionContext, List<object> appendixValues)
        {
            if (!TryAddAppendixValue(runningContext, expressionContext, appendixValues, Appendix1Expression))
            {
                return;
            }
            if (!TryAddAppendixValue(runningContext, expressionContext, appendixValues, Appendix2Expression))
            {
                return;
            }
            if (!TryAddAppendixValue(runningContext, expressionContext, appendixValues, Appendix3Expression))
            {
                return;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="appendixValues"></param>
        /// <param name="appendixExpression"></param>
        /// <returns></returns>
        private static bool TryAddAppendixValue(IRunningContext runningContext, ExpressionContext expressionContext, List<object> appendixValues, Expression appendixExpression)
        {
            if (Expression.IsNullOrEmpty(appendixExpression))
            {
                return false;
            }

            appendixValues.Add(appendixExpression.Evaluate<object>(runningContext, expressionContext));
            return true;
        }

        #endregion

        #region 引用多表和引用单表

        /// <summary>
        /// 引用多表和引用单表
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetCiteBfield"></param>
        /// <param name="sourceValue"></param>
        /// <param name="appendixValues"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractCiteBfield targetCiteBfield, object sourceValue, object[] appendixValues)
        {
            // 为空或空字符串时，不进行装填
            if (sourceValue == null || (sourceValue is string && String.IsNullOrEmpty((string)sourceValue)))
            {
                return;
            }

            if (targetCiteBfield is AbstractSiciteBfield)
            {
                Fill(runningContext, expressionContext, target, (AbstractSiciteBfield)targetCiteBfield, sourceValue, appendixValues);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetSiciteBfield"></param>
        /// <param name="sourceValue"></param>
        /// <param name="appendixValues"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractSiciteBfield targetSiciteBfield, object sourceValue, object[] appendixValues)
        {
            Bentity foreignBentity = runningContext.Service<IBentityService>().Get(targetSiciteBfield.EntitySicite.TargetEntityName);

            bool success = false;
            if (citeTargetIdentifyBfield != null || !String.IsNullOrEmpty(citeTargetCondition))
            {
                success = FillForeignByBfield(runningContext, expressionContext, target, targetSiciteBfield, sourceValue, appendixValues, foreignBentity, citeTargetIdentifyBfield, false);
            }
            else if (foreignBentity.TokenBfield != null && foreignBentity.TokenBfield != citeTargetIdentifyBfield)
            {
                // 层次数据默认优先忽略唯一性判断，提高效率
                bool ignoreUnique = foreignBentity.Entity.Tree != null;
                success = FillForeignByBfield(runningContext, expressionContext, target, targetSiciteBfield, sourceValue, appendixValues, foreignBentity, (AbstractNativeBfield)foreignBentity.TokenBfield, ignoreUnique);
                if (!success)
                {
                    // 再次尝试，与之前相反的参数
                    success = FillForeignByBfield(runningContext, expressionContext, target, targetSiciteBfield, sourceValue, appendixValues, foreignBentity, (AbstractNativeBfield)foreignBentity.TokenBfield, !ignoreUnique);
                }
            }

            if (!success)
            {
                FillForeignById(runningContext, expressionContext, target, targetSiciteBfield, sourceValue, appendixValues, foreignBentity);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetSiciteBfield"></param>
        /// <param name="sourceValue"></param>
        /// <param name="appendixValues"></param>
        /// <param name="foreignBentity"></param>
        /// <returns></returns>
        private bool FillForeignById(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractSiciteBfield targetSiciteBfield, object sourceValue, object[] appendixValues, Bentity foreignBentity)
        {
            // 无标志字段时，采用标识方式导入
            Comb id;
            if (sourceValue is Comb)
            {
                id = (Comb)sourceValue;
            }
            else if (sourceValue is DataKey)
            {
                id = ((DataKey)sourceValue).Id;
            }
            else
            {
                try
                {
                    id = Plain.DeserializeComb((string)sourceValue);
                }
                catch
                {
                    // 忽略转换错误
                    return false;
                }
            }

            Edata foreignData;
            if (Inquiry.TryGet(runningContext, new DataKey(foreignBentity.Entity.Sn, id), out foreignData))
            {
                target.SetDataKey(targetSiciteBfield.EntitySicite, foreignData.DataKey);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetSiciteBfield"></param>
        /// <param name="sourceValue"></param>
        /// <param name="appendixValues"></param>
        /// <param name="foreignBentity"></param>
        /// <param name="identifyBfield"></param>
        /// <param name="ignoreUnique">忽略唯一项判断（比如树形数据的上一级）</param>
        /// <returns></returns>
        private bool FillForeignByBfield(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractSiciteBfield targetSiciteBfield, object sourceValue, object[] appendixValues, Bentity foreignBentity, AbstractNativeBfield identifyBfield, bool ignoreUnique)
        {
            EntityField identifyField = identifyBfield.EntityFields[0];
            Expression condition;
            if (!Expression.IsNullOrEmpty(CiteTargetCondition))
            {
                condition = CiteTargetCondition;
            }
            else if (!ignoreUnique && identifyField.Unique)
            {
                condition = VariableExpression.Eq(identifyField.Name, sourceValue);
                int appendixValueIndex = 0;
                foreach (string fieldName in identifyField.UniquePartners)
                {
                    object appendixValue = null;
                    if (appendixValueIndex < appendixValues.Length)
                    {
                        appendixValue = appendixValues[appendixValueIndex];
                    }
                    condition = Expression.And(condition, VariableExpression.Eq(fieldName, appendixValue));
                }
            }
            else
            {
                condition = VariableExpression.Eq(identifyField.Name, sourceValue);
            }

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(foreignBentity.EntityName).Add(condition);

            Edata foreignData = criteria.UniqueResult();
            if (foreignData == null)
            {
                if (!CreateCiteTarget)
                {
                    return false;
                }

                foreignData = foreignBentity.CreateNew(runningContext);
                if (identifyField.Unique)
                {
                    foreignData[identifyField.Name] = sourceValue;
                    int index = 0;
                    foreach (string fieldName in identifyField.UniquePartners)
                    {
                        foreignData[fieldName] = appendixValues[index++];
                    }
                }
                else
                {
                    foreignData[identifyField.Name] = sourceValue;
                }
                EdataAddCommand.Execute(runningContext, foreignData);
            }

            target.SetDataKey(targetSiciteBfield.EntitySicite, foreignData.DataKey);
            return true;
        }

        #endregion

        #region 单级分类字段

        /// <summary>
        /// 单级分类字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetIntCiteBfield"></param>
        /// <param name="sourceValue"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, IntCiteBfield targetIntCiteBfield, object sourceValue)
        {
            if (sourceValue == null)
            {
                return;
            }

            EntityField entityField = targetIntCiteBfield.EntityIntCite.LocalIdField;

            if (sourceValue is string)
            {
                if (String.IsNullOrEmpty((string)sourceValue))
                {
                    return;
                }

                // 按标志查找字典
                string sourceValueString = ((string)sourceValue).Trim();
                /*
                PanCategory panCategory = CategoryInquiry.Get(runningContext, targetIntCiteBfield.MinorForeign.ForeignEntityName);
                foreach (PanData categoryData in panCategory.DataSource)
                {
                    if (categoryData.GetToken().Equals(sourceValueString, StringComparison.InvariantCultureIgnoreCase))
                    {
                        target[entityField.Name] = categoryData[Category.Field_Value];
                        return;
                    }
                }*/

                // 按内部值查找
                /*
                int value;
                if (Int32.TryParse(sourceValueString, out value))
                {
                    if (panCategory.Contains(value))
                    {
                        target[entityField.Name] = value;
                        return;
                    }
                }*/

                // 处理自动新增
                if (CreateCiteTarget)
                {
                    Bentity categoryBentity = runningContext.Service<IBentityService>().Get(targetIntCiteBfield.EntityIntCite.TargetEntityName);
                    Edata newData = categoryBentity.CreateNew(runningContext);
                    //newData[categoryBentity.IntIdBfield.EntityFieldName] = panCategory.GetNewValue();
                    //categoryBentity.TokenBfield.SetValue(runningContext, newData, sourceValueString, false);
                    //runningContext.Execute(EdataAddCommand(newData));

                    target[entityField.Name] = newData.IntId;
                }
            }
            else if (sourceValue is int)
            {
                target[entityField.Name] = (int)sourceValue;
            }
        }

        #endregion

        #region 单字段

        /// <summary>
        /// 单字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetFieldBfield"></param>
        /// <param name="sourceValue"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractFieldBfield targetFieldBfield, object sourceValue)
        {
            // 为空或空字符串时，不进行装填
            if (sourceValue == null || (sourceValue is string && String.IsNullOrEmpty((string)sourceValue)))
            {
                return;
            }

            if (targetFieldBfield is AbstractBooleanBfield)
            {
                Fill(runningContext, expressionContext, target, (AbstractBooleanBfield)targetFieldBfield, sourceValue);
                return;
            }

            EntityField entityField = targetFieldBfield.EntityField;
            object value = sourceValue;
            if (entityField.DataType.NetType != sourceValue.GetType())
            {
                value = entityField.DataType.StringToObject(runningContext.Kernel, value.ToString());
            }

            target[entityField.Name] = value;
        }

        /// <summary>
        /// 单字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetBoolean"></param>
        /// <param name="sourceValue"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, BooleanBfield targetBoolean, object sourceValue)
        {
            EntityField entityField = targetBoolean.EntityField;
            object value = sourceValue;
            if (value is bool)
            {
                value = (bool)sourceValue;
            }
            else if (value is string)
            {
                string valueString = (string)value;
                if (string.Equals(valueString, "真", StringComparison.InvariantCultureIgnoreCase))
                {
                    value = true;
                }
                else
                {
                    value = Plain.DeserializeBoolean(valueString);
                }
            }
            else if (entityField.DataType.NetType != sourceValue.GetType())
            {
                value = entityField.DataType.StringToObject(runningContext.Kernel, value.ToString());
            }

            target[entityField.Name] = value;
        }

        #endregion
    }
}