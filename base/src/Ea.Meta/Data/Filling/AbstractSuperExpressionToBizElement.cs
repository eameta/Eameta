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
    /// 参数到业务元素（加强版）
    /// </summary>
    public abstract class AbstractSuperExpressionToBizElement : AbstractAnyToBfieldFillingItem
    {
        private string citeTargetIdentifyElementName;
        private string citeTargetConditionText;

        private Expression expression;
        private AbstractNativeBfield citeTargetIdentifyElement;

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
        /// 在引用目标表中用于唯一查找的业务元素（不指定则采用Token）
        /// </summary>
        public string CiteTargetIdentifyElementName
        {
            get;
            set;
        }

        /// <summary>
        /// 引用目标限制条件
        /// </summary>
        public Expression CiteTargetConditionText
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
        public Expression Appendix1ExpressionText
        {
            get;
            set;
        }

        /// <summary>
        /// 补充成员2
        /// </summary>
        public Expression Appendix2ExpressionText
        {
            get;
            set;
        }

        /// <summary>
        /// 补充成员3
        /// </summary>
        public Expression Appendix3ExpressionText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractNativeBfield CiteTargetIdentifyElement
        {
            get { return citeTargetIdentifyElement; }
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
                                 CiteTargetIdentifyElement != null ? "|按" + CiteTargetIdentifyElement.DisplayName.Get(runningContext) + "查找" : String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!String.IsNullOrEmpty(citeTargetIdentifyElementName) && TargetBfield is AbstractSiciteBfield)
            {
                citeTargetIdentifyElement = ((AbstractSiciteBfield)TargetBfield).TargetBentity.Fields.Get<AbstractNativeBfield>(citeTargetIdentifyElementName);
            }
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
            if (!TryAddAppendixValue(runningContext, expressionContext, appendixValues, Appendix1ExpressionText))
            {
                return;
            }
            if (!TryAddAppendixValue(runningContext, expressionContext, appendixValues, Appendix2ExpressionText))
            {
                return;
            }
            if (!TryAddAppendixValue(runningContext, expressionContext, appendixValues, Appendix3ExpressionText))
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
        /// <param name="targetBizCiting"></param>
        /// <param name="sourceValue"></param>
        /// <param name="appendixValues"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractCiteBfield targetBizCiting, object sourceValue, object[] appendixValues)
        {
            // 为空或空字符串时，不进行装填
            if (sourceValue == null || (sourceValue is string && String.IsNullOrEmpty((string)sourceValue)))
            {
                return;
            }

            if (targetBizCiting is AbstractSiciteBfield)
            {
                Fill(runningContext, expressionContext, target, (AbstractSiciteBfield)targetBizCiting, sourceValue, appendixValues);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetBizForeign"></param>
        /// <param name="sourceValue"></param>
        /// <param name="appendixValues"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractSiciteBfield targetBizForeign, object sourceValue, object[] appendixValues)
        {
            Bentity foreignBizTable = runningContext.Service<IBentityService>().Get(targetBizForeign.EntitySicite.TargetEntityName);

            bool success = false;
            if (citeTargetIdentifyElement != null || !String.IsNullOrEmpty(citeTargetConditionText))
            {
                success = FillBizForeignByIdentifyElement(runningContext, expressionContext, target, targetBizForeign, sourceValue, appendixValues, foreignBizTable, citeTargetIdentifyElement, false);
            }
            else if (foreignBizTable.TokenBfield != null && foreignBizTable.TokenBfield != citeTargetIdentifyElement)
            {
                // 层次数据默认优先忽略唯一性判断，提高效率
                bool ignoreUnique = foreignBizTable.Entity.Tree != null;
                success = FillBizForeignByIdentifyElement(runningContext, expressionContext, target, targetBizForeign, sourceValue, appendixValues, foreignBizTable, (AbstractNativeBfield)foreignBizTable.TokenBfield, ignoreUnique);
                if (!success)
                {
                    // 再次尝试，与之前相反的参数
                    success = FillBizForeignByIdentifyElement(runningContext, expressionContext, target, targetBizForeign, sourceValue, appendixValues, foreignBizTable, (AbstractNativeBfield)foreignBizTable.TokenBfield, !ignoreUnique);
                }
            }

            if (!success)
            {
                FillBizForeignById(runningContext, expressionContext, target, targetBizForeign, sourceValue, appendixValues, foreignBizTable);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="target"></param>
        /// <param name="targetBizForeign"></param>
        /// <param name="sourceValue"></param>
        /// <param name="appendixValues"></param>
        /// <param name="foreignBizTable"></param>
        /// <returns></returns>
        private bool FillBizForeignById(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractSiciteBfield targetBizForeign, object sourceValue, object[] appendixValues, Bentity foreignBizTable)
        {
            // 无标志业务元素时，采用标识方式导入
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
            if (Inquiry.TryGet(runningContext, new DataKey(foreignBizTable.Entity.Sn, id), out foreignData))
            {
                target.SetDataKey(targetBizForeign.EntitySicite, foreignData.DataKey);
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
        /// <param name="targetBizForeign"></param>
        /// <param name="sourceValue"></param>
        /// <param name="appendixValues"></param>
        /// <param name="foreignBizTable"></param>
        /// <param name="identifyElement"></param>
        /// <param name="ignoreUnique">忽略唯一项判断（比如树形数据的上一级）</param>
        /// <returns></returns>
        private bool FillBizForeignByIdentifyElement(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractSiciteBfield targetBizForeign, object sourceValue, object[] appendixValues, Bentity foreignBizTable, AbstractNativeBfield identifyElement, bool ignoreUnique)
        {
            EntityField identifyField = identifyElement.EntityFields[0];
            Expression condition;
            if (!Expression.IsNullOrEmpty(CiteTargetConditionText))
            {
                condition = CiteTargetConditionText;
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

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(foreignBizTable.EntityName).Add(condition);

            Edata foreignData = criteria.UniqueResult();
            if (foreignData == null)
            {
                if (!CreateCiteTarget)
                {
                    return false;
                }

                foreignData = foreignBizTable.CreateNew(runningContext);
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

            target.SetDataKey(targetBizForeign.EntitySicite, foreignData.DataKey);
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
        /// <param name="targetBizCategory"></param>
        /// <param name="sourceValue"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, IntCiteBfield targetBizCategory, object sourceValue)
        {
            if (sourceValue == null)
            {
                return;
            }

            EntityField modelItem = targetBizCategory.EntityIntCite.LocalIdField;

            if (sourceValue is string)
            {
                if (String.IsNullOrEmpty((string)sourceValue))
                {
                    return;
                }

                // 按标志查找字典
                string sourceValueString = ((string)sourceValue).Trim();
                /*
                PanCategory panCategory = CategoryInquiry.Get(runningContext, targetBizCategory.MinorForeign.ForeignEntityName);
                foreach (PanData categoryData in panCategory.DataSource)
                {
                    if (categoryData.GetToken().Equals(sourceValueString, StringComparison.InvariantCultureIgnoreCase))
                    {
                        target[modelItem.Name] = categoryData[Category.Field_Value];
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
                        target[modelItem.Name] = value;
                        return;
                    }
                }*/

                // 处理自动新增
                if (CreateCiteTarget)
                {
                    Bentity categoryBizTable = runningContext.Service<IBentityService>().Get(targetBizCategory.EntityIntCite.TargetEntityName);
                    Edata newData = categoryBizTable.CreateNew(runningContext);
                    //newData[categoryBizTable.IntIdBfield.EntityFieldName] = panCategory.GetNewValue();
                    //categoryBizTable.TokenBfield.SetValue(runningContext, newData, sourceValueString, false);
                    //runningContext.Execute(EdataAddCommand(newData));

                    target[modelItem.Name] = newData.IntId;
                }
            }
            else if (sourceValue is int)
            {
                target[modelItem.Name] = (int)sourceValue;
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
        /// <param name="targetBizEntityItemElement"></param>
        /// <param name="sourceValue"></param>
        private void Fill(IRunningContext runningContext, ExpressionContext expressionContext, Edata target, AbstractFieldBfield targetBizEntityItemElement, object sourceValue)
        {
            // 为空或空字符串时，不进行装填
            if (sourceValue == null || (sourceValue is string && String.IsNullOrEmpty((string)sourceValue)))
            {
                return;
            }

            if (targetBizEntityItemElement is AbstractBooleanBfield)
            {
                Fill(runningContext, expressionContext, target, (AbstractBooleanBfield)targetBizEntityItemElement, sourceValue);
                return;
            }

            EntityField modelItem = targetBizEntityItemElement.EntityField;
            object value = sourceValue;
            if (modelItem.DataType.NetType != sourceValue.GetType())
            {
                value = modelItem.DataType.StringToObject(runningContext.Kernel, value.ToString());
            }

            target[modelItem.Name] = value;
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
            EntityField modelItem = targetBoolean.EntityField;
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
            else if (modelItem.DataType.NetType != sourceValue.GetType())
            {
                value = modelItem.DataType.StringToObject(runningContext.Kernel, value.ToString());
            }

            target[modelItem.Name] = value;
        }

        #endregion
    }
}