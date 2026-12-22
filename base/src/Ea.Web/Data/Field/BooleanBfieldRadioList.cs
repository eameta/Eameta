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
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractBooleanBfield))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Boolean))]
    [XmlSerializable(IgnoreProperties = new string[]{ nameof(Controls) })]
    [GuidAttribute("86f36c03-133e-4d90-bdc9-ac9e5103504f")] //036cf3863e13904dbdc9ac9e5103504f
    public sealed class BooleanBfieldRadioList : RadioList<bool>, IBfieldControl, IEdataControl, IFormControl
    {
        private readonly HtmlInputRadio trueRadio;
        private readonly HtmlLabel trueLabel;
        private readonly HtmlInputRadio falseRadio;
        private readonly HtmlLabel falseLabel;

        private AbstractBooleanBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        public BooleanBfieldRadioList()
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
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据名（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private AbstractBooleanBfield Bfield
        {
            get { return bfield ??= (AbstractBooleanBfield)GetBentity(EntityName).Get(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected override bool GetInitialValue(DataContext parent, DataContext current)
        {
            Edata data = current.Get<Edata>(DataName);
            return data.GetBoolean(Bfield.EntityFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = DataContext.Get<Edata>(DataName);
            BfieldRuntimeAccess runtimeAccess = DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(RunningContext, Bfield.Name, data);
            if (runtimeAccess.IsNone())
            {
                Visible = false;
                return;
            }

            if (runtimeAccess.IsReadOnly())
            {
                trueRadio.AddAttribute(HtmlAttribute.Disabled, HtmlAttributeValue.ON);
                falseRadio.AddAttribute(HtmlAttribute.Disabled, HtmlAttributeValue.ON);
            }

            // 输出数据岛联动所需的属性，并以真值单选框作为客户端脚本的入口
            trueRadio.IsShowClientId = true;
            falseRadio.IsShowClientId = true;
            HtmlInputRadio[] radios = new HtmlInputRadio[] { trueRadio, falseRadio };
            foreach (HtmlInputRadio radio in radios)
            {
                radio.AddAttribute(HtmlAttribute.DataEntity, Plain.Serialize(data.EntitySn));
                radio.AddAttribute(HtmlAttribute.DataId, Plain.Serialize(data.Id));
                radio.AddAttribute(HtmlAttribute.DataField, Bfield.EntityFieldName);
                radio.AddAttribute(HtmlAttribute.DataBfield, Bfield.Name);
            }

            trueRadio.Value = Plain.Serialize(true);
            falseRadio.Value = Plain.Serialize(false);

            // 注册客户端数据岛联动
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(trueRadio).Append(".BooleanBfieldRadioList();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            trueLabel.Content = Bfield.GetTrueText(RunningContext);
            trueRadio.Value = Plain.Serialize(true);

            falseLabel.Content = Bfield.GetFalseText(RunningContext);
            falseRadio.Value = Plain.Serialize(false);

            base.Render(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            bool value = GetPostBackValue();
            Edata data = DataContext.Get<Edata>(DataName);
            data[Bfield.EntityFieldName] = value;
        }
    }
}