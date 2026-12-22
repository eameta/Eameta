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
using Ea.Data.Operational;
using Ea.Net;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractSiciteBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("fad67403-91ad-4471-8639-566629d3bbae")] //0374d6faad9171448639566629d3bbae
    public sealed class SiciteBfieldInput : AbstractHtmlInputValue<string>, IBfieldControl, IEdataControl
    {
        private AbstractSiciteBfield bfield;
        private BfieldRuntimeAccess runtimeAccess;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string BfieldName { get; set; }

        /// <summary>
        /// 数据名（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix { get; set; }

        /// <summary>
        /// 目标表查询操作
        /// </summary>
        [AdvancedProperty]
        public Comb TargetOperationId { get; set; }

        /// <summary>
        /// 选项模版（支持表达式估值，数据源为引用目标表）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string ItemTemplate { get; set; }

        /// <summary>
        /// 选项表格式
        /// </summary>
        [PropertyDesigner]
        public bool? OptionTable { get; set; }

        /// <summary>
        /// 
        /// </summary>
        private AbstractSiciteBfield Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Fields.Get<AbstractSiciteBfield>(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string InitialValue { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        private Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName);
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
                EntitySicite sicite = Bfield.EntitySicite;
                DataKey dataKey = data.GetDataKey(sicite);

                string popupUrl = String.Empty;
                Responder popupResponder;
                if (SinglePickerOptions.TryGetResponder(RunningContext, Bfield, out popupResponder))
                {
                    popupUrl = UrlBuilder.Create(RunningContext, popupResponder.Key).ToAbsoluteUrl(RunningContext, Request);
                }

                Attributes.Add(HtmlAttribute.DataEntity, Plain.Serialize(data.EntitySn));
                Attributes.Add(HtmlAttribute.DataId, Plain.Serialize(data.Id));
                Attributes.Add(HtmlAttribute.DataField, sicite.LocalIdField.Name);
                Attributes.Add(HtmlAttribute.DataBfield, sicite.Name);
                Attributes.Add(HtmlAttribute.DataValue, Plain.Serialize(dataKey.Id));
                Attributes.Add(HtmlAttribute.DataPopup, popupUrl);
                Attributes.Add(HtmlAttribute.DataTargetEntity, Plain.Serialize(sicite.TargetEntity.Sn));

                // 选项模版（压缩后传输，避免 URL 过长）
                if (!string.IsNullOrEmpty(ItemTemplate))
                {
                    Attributes.Add("data-item-template", Util.ZipBase64Url(ItemTemplate));
                }

                // 目标表查询操作
                Comb? targetOperationId = TargetOperationId;
                if (targetOperationId == null || targetOperationId.Value.IsEmpty)
                {
                    targetOperationId = BentityOperation.NullSafeGetDefault<QueryOperation>(RunningContext, Bfield.TargetBentity.EntityName)?.Id;
                }
                if (targetOperationId != null && !targetOperationId.Value.IsEmpty)
                {
                    Attributes.Add("data-target-operation", targetOperationId.Value.ToString());
                }

                string token;
                if (Inquiry.TryGetToken(RunningContext, dataKey, out token))
                {
                    InitialValue = token;
                }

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

                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".SiciteBfieldInput();"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (OptionTable == true)
            {
                writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, InputGroupCssName.InputGroup, FormCssName.CiteInput, FormCssName.CiteTable));
            }
            else
            {
                writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, InputGroupCssName.InputGroup, FormCssName.CiteInput));
            }
            writer.RenderBeginTag(HtmlTag.Div);
            base.Render(writer);

            // dropdown-menu
            writer.AddAttribute(HtmlAttribute.Class, "dropdown-menu");
            writer.RenderBeginTag(HtmlTag.Ul);
            writer.RenderEndTag();

            // </div>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string SerializeValue(string value)
        {
            return Bfield.Format(RunningContext, value, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = GetEdata(DataContext);
            Comb value;
            if (Form.TryGet(JoinUniqueId(UniqueId, "a"), out value))
            {
                data[Bfield.EntitySicite.LocalIdFieldName] = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="throwOnError"></param>
        /// <returns></returns>
        protected override bool Validate(IRunningContext runningContext, bool throwOnError)
        {
            try
            {
                AbstractSiciteBfield currentBfield = (AbstractSiciteBfield)runningContext.Service<IBentityService>().Get(EntityName).Get(BfieldName);
                return SinglePickerOptions.HasResponder(runningContext, currentBfield);
            }
            catch
            {
                if (throwOnError)
                {
                    throw;
                }
                return false;
            }
        }
    }
}