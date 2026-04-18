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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Ea.Json;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(DateTimeBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.DateTime))]
    [XmlSerializable]
    [GuidAttribute("9fd77403-d413-4e60-aeb8-89f747975b2a")] //0374d79f13d4604eaeb889f747975b2a
    public sealed class DateTimeBfieldInput : AbstractBfieldInput<DateTime, DateTimeBfield>
    {
        private BfieldRuntimeAccess runtimeAccess;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string SerializeValue(DateTime value)
        {
            if (value <= DateTimeUtil.MinValue || value >= DateTimeUtil.MaxValue)
            {
                return string.Empty;
            }
            return base.SerializeValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool EmptyInputEnable
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override DateTime EmptyInputValue
        {
            get
            {
                if (Expression.IsNullOrEmpty(Bfield.InitialValue))
                {
                    return DateTimeUtil.MinValue;
                }
                if (Bfield.InitialValue is ParameterExpression parameter)
                {
                    if (parameter.Name == DateTimeUtil.MaxValueParameterName)
                    {
                        return DateTimeUtil.MaxValue;
                    }
                }
                return DateTimeUtil.MinValue;
            }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = GetEdata(DataContext);
            runtimeAccess = DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(RunningContext, Bfield.Name, data);

            if (runtimeAccess.IsNone())
            {
                Visible = false;
            }
            else
            {
                IsShowClientId = true;

                if (runtimeAccess.IsReadOnly())
                {
                    Attributes.Add(HtmlAttribute.ReadOnly, HtmlAttributeValue.ON);
                }
                else
                {
                    if (runtimeAccess.Current == BfieldAccess.Readable)
                    {
                        Attributes.Add(HtmlAttribute.ReadOnly, HtmlAttributeValue.ON);
                    }
                }

                JeDateUtil.ParseOptions(Bfield, out string format, out bool onClose);

                JsonDictionary jeOptions = new JsonDictionary()
                        .Add("format", format)
                        // 选中后关闭
                        .Add("onClose", onClose);

                ExpressionContext expressionContext = CreateExpressionContext();
                // 上下限
                if (!Expression.IsNullOrEmpty(Bfield.LowerLimit))
                {
                    DateTime lowerLimit = Bfield.LowerLimit.Evaluate<DateTime>(RunningContext, expressionContext);
                    jeOptions.Add("minDate", Plain.Serialize(lowerLimit));
                }
                if (!Expression.IsNullOrEmpty(Bfield.UpperLimit))
                {
                    DateTime upperLimit = Bfield.UpperLimit.Evaluate<DateTime>(RunningContext, expressionContext);
                    jeOptions.Add("maxDate", Plain.Serialize(upperLimit));
                }

                JsonDictionary options = new JsonDictionary().Add("je", jeOptions);

                JavascriptBuilder builder = new JavascriptBuilder().JQuery(this).Append(".DateTimeBfieldInput(").Append(options).Append(");");
                Script.RegisterAfterJs(builder);

            }
        }
    }
}
