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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractBooleanBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Boolean))]
    [XmlSerializable(IgnoreProperties = new string[]{nameof(Controls)})]
    [GuidAttribute("71f36c03-393c-4ecf-961d-36d51a92a471")] //036cf3713c39cf4e961d36d51a92a471
    public sealed class BooleanBfieldCheck : AbstractBfieldHtmlContainerElementControl<AbstractBooleanBfield>, IFormControl
    {
        private readonly HtmlInputCheckBox checkBox;
        private readonly HtmlInputString checkedInput;
        private readonly HtmlLabel falseLabel;
        private readonly HtmlLabel trueLabel;

        /// <summary>
        /// 
        /// </summary>
        public BooleanBfieldCheck(): base(HtmlTag.Div)
        {
            Controls.Add(falseLabel = new HtmlLabel());
            falseLabel.IsShowClientId = true;

            Controls.Add(checkBox = new HtmlInputCheckBox());
            checkBox.IsShowClientId = true;

            Controls.Add(trueLabel = new HtmlLabel());
            trueLabel.IsShowClientId = true;

            falseLabel.ForControl = checkBox;
            trueLabel.ForControl = checkBox;

            Controls.Add(checkedInput = new HtmlInputString(HtmlInputType.Hidden));
            checkedInput.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool EnableDefaultCssName
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool AsSwitch
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Inline
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IsShowLabel
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = GetEdata(DataContext);

            checkBox.Attributes.Add(HtmlAttribute.DataEntity, Plain.Serialize(data.EntitySn));
            checkBox.Attributes.Add(HtmlAttribute.DataId, Plain.Serialize(data.Id));
            checkBox.Attributes.Add(HtmlAttribute.DataBfield, Bfield.Name);
            checkBox.Attributes.Add(HtmlAttribute.DataField, Bfield.EntityField.Name);
            checkBox.Attributes.Add("data-hidden", checkedInput.ClientId);
            checkBox.Attributes.Add("ea-switch-type", "two");
            checkBox.Attributes.Add("ea-switch-false-label", falseLabel.ClientId);
            checkBox.Attributes.Add("ea-switch-true-label", trueLabel.ClientId);

            BfieldRuntimeAccess runtimeAccess = DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(RunningContext, Bfield.Name, data);

            if (runtimeAccess.IsReadOnly())
            {
                checkBox.Attributes.Add(HtmlAttribute.Disabled, HtmlAttributeValue.ON);
            }

            checkBox.InitialChecked = data.GetBoolean(Bfield.EntityFieldName);
            checkedInput.InitialValue = checkBox.InitialChecked ? "1" : "0";
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(checkBox).Append(".BooleanBfieldCheckBox().eaSwitch();"));
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            base.CreateChildControls();
            checkBox.DefaultCssNameEnable = EnableDefaultCssName;
            if (IsShowLabel)
            {
                falseLabel.SetContent(Bfield.GetFalseText(RunningContext));
                trueLabel.SetContent(Bfield.GetTrueText(RunningContext));
            }
            HtmlInputCheckBox.SetUsualCss(this, checkBox, trueLabel, AsSwitch, Inline);
            falseLabel.AddCss(FormCssName.FormCheckLabel);
            AddCss(FormCssName.FormSwitch2Label);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            string checkedString;
            if (checkedInput.TryGetPostBackValue(out checkedString))
            {
                Edata data = GetEdata(DataContext);
                data[Bfield.EntityFieldName] = checkedString == "1";
            }
        }
    }
}