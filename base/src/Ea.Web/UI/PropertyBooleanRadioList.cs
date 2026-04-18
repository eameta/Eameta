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

using Ea.Data;
using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyBooleanRadioList<TData>: RadioList<bool>, INamingContainer
    {
        private string dataName;
        private string propertyName;

        private readonly HtmlInputRadio trueRadio;
        private readonly HtmlLabel trueLabel;
        private readonly HtmlInputRadio falseRadio;
        private readonly HtmlLabel falseLabel;

        /// <summary>
        /// 
        /// </summary>
        public PropertyBooleanRadioList()
        {
            trueLabel = new HtmlLabel();
            trueRadio = new HtmlInputRadio();
            trueRadio.DefaultCssNameEnable = false;
            trueRadio.WrapLable(trueLabel, true).AppendTo(Controls);

            falseLabel = new HtmlLabel();
            falseRadio = new HtmlInputRadio();
            falseRadio.DefaultCssNameEnable = false;
            falseRadio.WrapLable(falseLabel, true).AppendTo(Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyBooleanRadioList(string propertyName) : this(propertyName, BooleanMeaning.TrueFalse)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="usualMeaning"></param>
        public PropertyBooleanRadioList(string propertyName, BooleanMeaning usualMeaning) : this()
        {
            this.propertyName = propertyName;
            UsualMeaning = usualMeaning;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get { return dataName; }
            set { dataName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get { return propertyName; }
            set { propertyName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public BooleanMeaning UsualMeaning
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected override bool GetInitialValue(DataContext parent, DataContext current)
        {
            TData data = DataContext.Get<TData>(DataName);
            return Eval.Do<bool>(Kernel, data, PropertyName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            trueRadio.Value = Plain.Serialize(true);
            falseRadio.Value = Plain.Serialize(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            trueLabel.Content = BooleanUtil.GetDisplayName(Kernel, UsualMeaning, true);
            trueRadio.Value = Plain.Serialize(true);

            falseLabel.Content = BooleanUtil.GetDisplayName(Kernel, UsualMeaning, false);
            falseRadio.Value = Plain.Serialize(false);

            base.Render(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData data = DataContext.Get<TData>(DataName);
            Eval.SetProperty(Kernel, data, PropertyName, GetPostBackValue());
        }
    }
}
