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
using System.Text;
using Ea.Data;
using Ea.Web.Mold;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractBiciteBfield), IsDefault = true, FilterType = typeof(ControlFilter))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("cdd57403-d16b-45a9-91a4-b5bf3c2f51da")] //0374d5cd6bd1a94591a4b5bf3c2f51da
    public sealed class BiciteBfieldInput : AbstractHtmlInputValue<string>, IBfieldControl, IEdataControl
    {
        private AbstractBiciteBfield bfield;
        private BfieldRuntimeAccess runtimeAccess;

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
        public string JoinPrefix { get; set; }

        /// <summary>
        /// 
        /// </summary>
        private AbstractBiciteBfield Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Fields.Get<AbstractBiciteBfield>(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string InitialValue
        {
            get;
            set;
        }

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
                EntityBicite bicite = Bfield.EntityBicite;
                DataKey dataKey;
                if (!(IsPostBack && TryGetPostBack(out dataKey)))
                {
                    dataKey = data.GetDataKey(bicite);
                }

                string popupUrl = String.Empty;
                Responder popupResponder;
                if (SinglePickerOptions.TryGetResponder(RunningContext, Bfield, out popupResponder))
                {
                    popupUrl = UrlBuilder.Create(RunningContext, popupResponder.Key).ToAbsoluteUrl(RunningContext, Request);
                }

                Attributes.Add(HtmlAttribute.DataEntity, Plain.Serialize(data.EntitySn));
                Attributes.Add(HtmlAttribute.DataId, Plain.Serialize(data.Id));
                Attributes.Add(HtmlAttribute.DataField, bicite.LocalIdField.Name);
                Attributes.Add(HtmlAttribute.DataField2, bicite.LocalTargetField.Name);
                Attributes.Add(HtmlAttribute.DataBfield, bicite.Name);
                Attributes.Add(HtmlAttribute.DataValue, Plain.Serialize(dataKey));
                Attributes.Add(HtmlAttribute.DataPopup, popupUrl);
                Attributes.Add(HtmlAttribute.DataBfield, bfield.Name);
                if (!dataKey.IsEmpty)
                {
                    Attributes.Add("data-field2-value-display", GetBentity(dataKey.EntitySn).DisplayName.Get(RunningContext));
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

                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".BiciteBfieldInput();"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, InputGroupCssName.InputGroup));
            writer.RenderBeginTag(HtmlTag.Div);
            base.Render(writer);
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
        /// <param name="dataKey"></param>
        /// <returns></returns>
        private bool TryGetPostBack(out DataKey dataKey)
        {
            Comb valueId;
            if (Form.TryGet(JoinUniqueId(UniqueId, "id"), out valueId))
            {
                int valueTarget = Form.Get<int>(JoinUniqueId(UniqueId, "target"));
                dataKey = new DataKey(valueTarget, valueId);
                return true;
            }
            dataKey = DataKey.Empty;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = GetEdata(DataContext);
            DataKey value;
            if (TryGetPostBack(out value))
            {
                data[Bfield.EntityBicite.LocalIdFieldName] = value.Id;
                data[Bfield.EntityBicite.LocalTargetFieldName] = value.EntitySn;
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
                AbstractBiciteBfield currentBfield = (AbstractBiciteBfield)runningContext.Service<IBentityService>().Get(EntityName).Get(BfieldName);
                return BiciteBfieldSinglePickerPopup.HasResponder(runningContext, currentBfield);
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

        /// <summary>
        /// 
        /// </summary>
        private sealed class ControlFilter : IDataControlFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="creationOptions"></param>
            /// <returns></returns>
            public bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions)
            {
                if (creationOptions.Bfield is AbstractBiciteBfield biciteBfield)
                {
                    return !biciteBfield.IsAuto;
                }
                return false;
            }
        }
    }
}