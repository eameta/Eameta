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
using Ea.Expressive;
using Ea.Expressive.SystemParameters;
using Ea.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(DateTimeOffsetType))]
    public abstract class AbstractDateTimeOffsetLowBfield : AbstractFieldBfield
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
                if (parameterExpression.Name == MinDateTimeOffsetLowParameter.NAME)
                {
                    EntityField.InitialValue = Plain.Serialize(DateTimeOffsetType.Low.MinValue);
                    return;
                }
                else if (parameterExpression.Name == MaxDateTimeOffsetLowParameter.NAME)
                {
                    EntityField.InitialValue = Plain.Serialize(DateTimeOffsetType.Low.MaxValue);
                    return;
                }
            }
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
            if (!EntityField.DataType.IsActual(value))
            {
                return string.Empty;
            }

            DateTimeOffset dateTimeOffset = ((DateTimeOffset)value).ToLocalTime();
            if (!string.IsNullOrEmpty(formatString))
            {
                return dateTimeOffset.ToString(formatString);
            }

            return dateTimeOffset.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetSampleText(IRunningContext runningContext)
        {
            return InnerFormat(runningContext, DateTimeOffsetType.Low.Regular(DateTimeOffset.Now), null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public Expression CreateRangeCondition(DateTimeOffset start, DateTimeOffset end)
        {
            if (start > DateTimeOffsetType.Low.MinValue)
            {
                if (end < DateTimeOffsetType.Low.MaxValue)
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
                if (end < DateTimeOffsetType.Low.MaxValue)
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
            DateTimeOffsetLowBfield bfield = new DateTimeOffsetLowBfield();
            bfield.Name = name ?? Name;
            return bfield;
        }
    }
}
