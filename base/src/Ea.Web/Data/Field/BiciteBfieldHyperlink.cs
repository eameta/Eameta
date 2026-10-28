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
using Ea.Net;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractBiciteBfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("b7a69b03-fb74-41cf-9446-b4f78df61460")] //039ba6b774fbcf419446b4f78df61460
    public sealed class BiciteBfieldHyperlink : AbstractHtmlA, IBfieldControl, IDataControl
    {
        private AbstractBiciteBfield bfield;
        BiciteResponders responders;

        /// <summary>
        /// 
        /// </summary>
        public BiciteResponders Responders
        {
            get => responders ??= new BiciteResponders(this, nameof(Responders));
            set
            {
                if (value != null)
                {
                    value.PropertyName = nameof(Responders);
                    value.SetParentMetaModel(this);
                }
                responders = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override ResponderKey ResponderKey { get => base.ResponderKey; set => base.ResponderKey = value; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override QueryStringFilling QueryStringFilling { get => base.QueryStringFilling; set => base.QueryStringFilling = value; }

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
        private AbstractBiciteBfield Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Fields.Get<AbstractBiciteBfield>(BfieldName); }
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
        protected override void PreRendering()
        {
            base.PreRendering();

            BfieldRuntimeAccess runtimeAccess = DataResource.Items.Contains<BentityRuntimeAccess>(DataName) ? DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(Bfield.Name) : null;

            if (runtimeAccess != null && runtimeAccess.IsNone())
            {
                Visible = false;
                return;
            }
            else
            {
                Edata data = GetEdata(DataContext);
                EntityBicite bicite = Bfield.EntityBicite;
                DataKey dataKey = data.GetDataKey(bicite);

                if (dataKey.IsEmpty)
                {
                    Visible = false;
                    return;
                }

                // 获取响应者
                Bentity bentity = GetBentity(dataKey.EntitySn);
                Responder responder;
                if (Responders.TryGetResponder(RunningContext, bentity.EntityName, out ResponderKey responderKey))
                {
                    responder = Responder.Get(RunningContext, responderKey);
                }
                else
                {
                    Visible = false;
                    return;
                }

                ResponderKey = responder.Key;
                ((IEdataLocalizer)responder.GetExtension(RunningContext)).AddParametersTo(RunningContext, dataKey, Parameters);

                if (Controls.Count == 0 && Inquiry.TryGetToken(RunningContext, dataKey, out string token))
                {
                    SetContent(token);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderOnDesigningIfEmpty(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(Bfield.DisplayName.Get(RunningContext), writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetUsualTarget(AnchorTarget.Modal);
        }
    }
}