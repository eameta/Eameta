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

using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Globalization;
using Ea.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractNumericBfield : AbstractFieldBfield
    {
        private MetaMultilingualText rangeValidationAlertMessage;

        /// <summary>
        /// 是否采用偏移更新方式（只能用于数值字段）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsUpdatingWithOffset
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsEmptiable
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract object Zero
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public override TextAlign DefaultTextAlign
        {
            get { return TextAlign.Right; }
        }

        /// <summary>
        /// 验证方式
        /// </summary>
        [XmlIgnoreValue(NumericBfieldValidationType.None)]
        public virtual NumericBfieldValidationType ValidationType
        {
            get;
            set;
        }

        /// <summary>
        /// 范围验证提示信息（上下限验证失败时使用）
        /// </summary>
        public MetaMultilingualText RangeValidationAlertMessage
        {
            get { return rangeValidationAlertMessage ??= new MetaMultilingualText(this, nameof(RangeValidationAlertMessage)); }
        }

        /// <summary>
        /// 下限值表达式
        /// </summary>
        public Expression LowerLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 直接估值后的下限值，用于简化计算
        /// </summary>
        public ClassNullable<object> LowerLimitValue
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private object GetLowerLimitValue(IRunningContext runningContext, Edata data)
        {
            if (LowerLimitValue.IsNull)
            {
                ExpressionContext expressionContext = new ExpressionContext(null, Parent.GetDynamicExpressionResource(runningContext));
                expressionContext.VariableSources.Set(Parent.SourcePrefix, data);
                return LowerLimit.Evaluate(runningContext, expressionContext, typeof(object));
            }
            else
            {
                return LowerLimitValue.Value;
            }
        }

        /// <summary>
        /// 包含下限值
        /// </summary>
        [XmlIgnoreValue(true)] 
        public bool IncludeLowerLimit
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 上限值表达式
        /// </summary>
        public Expression UpperLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 直接估值后的上限值，用于简化计算
        /// </summary>
        public ClassNullable<object> UpperLimitValue
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private object GetUpperLimitValue(IRunningContext runningContext, Edata data)
        {
            if (UpperLimitValue.IsNull)
            {
                ExpressionContext expressionContext = new ExpressionContext(null, Parent.GetDynamicExpressionResource(runningContext));
                expressionContext.VariableSources.Set(Parent.SourcePrefix, data);
                return UpperLimit.Evaluate(runningContext, expressionContext, typeof(object));
            }
            else
            {
                return UpperLimitValue.Value;
            }
        }

        /// <summary>
        /// 包含上限值
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IncludeUpperLimit
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);
            if (IsUpdatingWithOffset)
            {
                segments.Add(runningContext.Kernel.Resource.GetPropertyString(GetType(), nameof(IsUpdatingWithOffset)));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetEditTipImpl(IRunningContext runningContext)
        {
            if (ValidationType == NumericBfieldValidationType.Inclusive)
            {
                System.Text.StringBuilder builder = new();
                builder.Append("有效值范围：")
                    .Append(IncludeLowerLimit ? "[" : "(")
                    .Append(GetLowerLimit(runningContext))
                    .Append(",")
                    .Append(GetUpperLimit(runningContext))
                    .Append(IncludeUpperLimit ? "]" : ")");
                return builder.ToString();
            }
            else if (ValidationType == NumericBfieldValidationType.Exclusive)
            {
                System.Text.StringBuilder builder = new();
                builder.Append("有效值范围：")
                    .Append("(-∞,")
                    .Append(GetLowerLimit(runningContext))
                    .Append(IncludeLowerLimit ? ")" : "]")
                    .Append("和")
                    .Append(IncludeUpperLimit ? "(" : "[")
                    .Append(GetUpperLimit(runningContext))
                    .Append(", +∞]");
            }

            return base.GetEditTipImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected object GetLowerLimit(IRunningContext runningContext)
        {
            return GetLimit(runningContext, LowerLimitValue, LowerLimit);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected object GetUpperLimit(IRunningContext runningContext)
        {
            return GetLimit(runningContext, UpperLimitValue, UpperLimit);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private object GetLimit(IRunningContext runningContext, ClassNullable<object> value, Expression expression)
        {
            if (value == null || value.IsNull)
            {
                if (Expression.IsNullOrEmpty(expression))
                {
                    return runningContext.GetString(UsualText.Unlimited);
                }
                else
                {
                    ExpressionResource expressionResource = Parent.GetDynamicExpressionResource(runningContext);
                    return InitialValue?.GetDisplayPlain(runningContext, expressionResource);
                }
            }
            else
            {
                return value.Value;
            }
        }

        #region 验证

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool ValidateImpl(IRunningContext runningContext, Edata data, bool silence)
        {
            if (!base.ValidateImpl(runningContext, data, silence))
            {
                return false;
            }

            if (ValidationType == NumericBfieldValidationType.None)
            {
                return true;
            }

            object value = data[EntityField.Index];

            if (ValidationType == NumericBfieldValidationType.Inclusive)
            {
                if (!Expression.IsNullOrEmpty(LowerLimit))
                {
                    object lowerLimitValue = GetLowerLimitValue(runningContext, data);
                    int result = BaseTypeUtil.Compare(value, lowerLimitValue);
                    if (!(result > 0 || (result == 0 && IncludeLowerLimit)))
                    {
                        if (silence)
                        {
                            return false;
                        }
                        else
                        {
                            string alertMessage = RangeValidationAlertMessage.Get(runningContext);
                            if (string.IsNullOrEmpty(alertMessage))
                            {
                                alertMessage = string.Format("值“{0}”已超出下限值“{1}”", value, lowerLimitValue);
                            }
                            throw BentityValidatingException.Create(runningContext, alertMessage, data.DataKey, Name);
                        }
                    }
                }

                if (!Expression.IsNullOrEmpty(UpperLimit))
                {
                    object upperLimitValue = GetUpperLimitValue(runningContext, data);
                    int result = BaseTypeUtil.Compare(value, upperLimitValue);
                    if (!(result < 0 || (result == 0 && IncludeUpperLimit)))
                    {
                        if (silence)
                        {
                            return false;
                        }
                        else
                        {
                            string alertMessage = RangeValidationAlertMessage.Get(runningContext);
                            if (string.IsNullOrEmpty(alertMessage))
                            {
                                alertMessage = string.Format("值“{0}”已超出上限值“{1}”", value, upperLimitValue);
                            }
                            throw BentityValidatingException.Create(runningContext, alertMessage, data.DataKey, Name);
                        }
                    }
                }
            }
            else
            {
                if (!Expression.IsNullOrEmpty(LowerLimit))
                {
                    object lowerLimitValue = GetLowerLimitValue(runningContext, data);
                    int result = BaseTypeUtil.Compare(value, lowerLimitValue);
                    if (!(result < 0 || (result == 0 && IncludeLowerLimit)))
                    {
                        if (silence)
                        {
                            return false;
                        }
                        else
                        {
                            string alertMessage = RangeValidationAlertMessage.Get(runningContext);
                            if (string.IsNullOrEmpty(alertMessage))
                            {
                                alertMessage = string.Format("值“{0}”已超出下限值“{1}”", value, lowerLimitValue);
                            }
                            throw BentityValidatingException.Create(runningContext, alertMessage, data.DataKey, Name);
                        }
                    }
                }

                if (!Expression.IsNullOrEmpty(UpperLimit))
                {
                    object upperLimitValue = GetUpperLimitValue(runningContext, data);
                    int result = BaseTypeUtil.Compare(value, upperLimitValue);
                    if (!(result > 0 || (result == 0 && IncludeUpperLimit)))
                    {
                        if (silence)
                        {
                            return false;
                        }
                        else
                        {
                            string alertMessage = RangeValidationAlertMessage.Get(runningContext);
                            if (string.IsNullOrEmpty(alertMessage))
                            {
                                alertMessage = string.Format("值“{0}”已超出上限值“{1}”", value, upperLimitValue);
                            }
                            throw BentityValidatingException.Create(runningContext, alertMessage, data.DataKey, Name);
                        }
                    }
                }
            }

            return true;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.PostInitialize(runningContext, configurator);

            // 提前估值上下限直接量，提高效率
            if (ValidationType != NumericBfieldValidationType.None)
            {
                if (!Expression.IsNullOrEmpty(LowerLimit) && LowerLimit is ValueExpression value1)
                {
                    LowerLimitValue = new ClassNullable<object>(value1.ObjectValue);
                }

                if (!Expression.IsNullOrEmpty(UpperLimit) && UpperLimit is ValueExpression value2)
                {
                    UpperLimitValue = new ClassNullable<object>(value2.ObjectValue);
                }
            }
        }

        /// <summary>
        /// 创建范围查询或估值条件
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public Expression CreateRangeCondition(object start, object end)
        {
            if (start != null)
            {
                if (end != null)
                {
                    return new AndExpression(VariableExpression.Ge(EntityFieldName, start), VariableExpression.Le(EntityFieldName, end));
                }
                else
                {
                    return VariableExpression.Ge(EntityFieldName, start);
                }
            }
            else
            {
                if (end != null)
                {
                    return VariableExpression.Le(EntityFieldName, end);
                }
                else
                {
                    return null;
                }
            }
        }
    }
}