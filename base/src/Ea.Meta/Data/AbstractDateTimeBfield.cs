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

using Ea.Data.Primitive;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Expressive.SystemParameters;
using Ea.UI;
using Ea.ValueRanging;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(DateTimeType))]
    public abstract class AbstractDateTimeBfield : AbstractFieldBfield
    {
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
        /// 编辑精度（默认到天）
        /// </summary>
        [XmlIgnoreValue(DateTimePrecise.Day)]
        [EnumValueRange(typeof(DateTimePrecise), DateTimePrecise.Day, Excludes = new object[] { DateTimePrecise.Millisecond })]
        public virtual DateTimePrecise EditingPrecise
        {
            get;
            set;
        } = DateTimePrecise.Day;

        /// <summary>
        /// 固定时间
        /// </summary>
        [XmlIgnoreValue(UsualTime.None)]
        [EnumValueRange(typeof(UsualTime), UsualTime.None)]
        public virtual UsualTime FixedTime
        {
            get;
            set;
        } = UsualTime.None;

        /// <summary>
        /// 是否为协调世界时（用于显示和编辑时自动换算）
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool IsUtc
        {
            get;
            set;
        }

        /// <summary>
        /// 下限
        /// </summary>
        public Expression LowerLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 上限
        /// </summary>
        public Expression UpperLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override TextAlign DefaultTextAlign
        {
            get { return TextAlign.Center; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void SetInitialValue(Expression value)
        {
            base.SetInitialValue(value);

            if (EntityField != null && value is ParameterExpression parameterExpression)
            {
                if (parameterExpression.Name == MinDateTimeParameter.NAME)
                {
                    EntityField.InitialValue = Plain.Serialize(DateTimeUtil.MinValue);
                    return;
                }
                else if (parameterExpression.Name == MaxDateTimeParameter.NAME)
                {
                    EntityField.InitialValue = Plain.Serialize(DateTimeUtil.MaxValue);
                    return;
                }
            }
        }

        #region 查询范围

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(10)]
        public int QueryStartOffset
        {
            get;
            set;
        } = 10;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(1)]
        public int QueryEndOffset
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public DateTimeRange GetQueryRange(IRunningContext runningContext)
        {
            DateTime start = new DateTime(DateTimeUtil.Now().Year - QueryStartOffset, 1, 1);
            DateTime end = new DateTime(DateTimeUtil.Now().Year + QueryEndOffset, 12, 31);
            return new DateTimeRange(start, end);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool ValidateImpl(IRunningContext runningContext, Edata data, bool silence)
        {
            if ( !base.ValidateImpl(runningContext, data, silence))
            {
                return false;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(string.Empty, data);

            if (LowerLimit != null && !LowerLimit.IsEmpty)
            {
                DateTime lowerLimitValue = LowerLimit.Evaluate<DateTime>(runningContext, expressionContext);
                if (lowerLimitValue > data.GetDateTime(EntityField.Name))
                {
                    if (silence)
                    {
                        return false;
                    }
                    else
                    {
                        throw BentityValidatingException.Create(runningContext, String.Format("不能小于下限值{0}", lowerLimitValue), data.DataKey, Name);
                    }
                }
            }

            if (UpperLimit != null && !UpperLimit.IsEmpty)
            {
                DateTime upperLimitValue = UpperLimit.Evaluate<DateTime>(runningContext, expressionContext);
                if (upperLimitValue < data.GetDateTime(EntityField.Name))
                {
                    if (silence)
                    {
                        return false;
                    }
                    else
                    {
                        throw BentityValidatingException.Create(runningContext, String.Format("不能大于上限值{0}", upperLimitValue), data.DataKey, Name);
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            DateTime dateTime = (DateTime)value;
            if (!DateTimeUtil.IsActual(dateTime))
            {
                return String.Empty;
            }
            if (!string.IsNullOrEmpty(formatString))
            {
                return dateTime.ToString(formatString);
            }
            string result = Formatter.DateTime(DateTimeUtil.ChangeTime(dateTime, FixedTime), EditingPrecise);
            return IsUtc ? $"{result}Z" : result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetSampleText(IRunningContext runningContext)
        {
            return InnerFormat(runningContext, DateTimeUtil.Now(), null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public Expression CreateRangeCondition(DateTime start, DateTime end)
        {
            if (start > DateTimeUtil.MinValue)
            {
                if (end < DateTimeUtil.MaxValue)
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
                if (end < DateTimeUtil.MaxValue)
                {
                    return VariableExpression.Le(EntityFieldName, end);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        protected override AbstractNativeBfield CreateForViewBfield(IRunningContext runningContext, string name)
        {
            DateTimeBfield dateTimeBfield = new DateTimeBfield();
            dateTimeBfield.Name = name ?? Name;
            return dateTimeBfield;
        }
    }
}
