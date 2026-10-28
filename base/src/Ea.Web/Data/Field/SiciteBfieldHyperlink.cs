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
    [DataControlDescription(DataControlTargets.View, typeof(AbstractSiciteBfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("47937903-1781-4838-9ce8-0253ca947675")] //03799347811738489ce80253ca947675
    public sealed class SiciteBfieldHyperlink : AbstractHtmlA, IBfieldControl, IDataControl
    {
        private AbstractSiciteBfield bfield;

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
        private AbstractSiciteBfield Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Fields.Get<AbstractSiciteBfield>(BfieldName); }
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
                EntitySicite sicite = Bfield.EntitySicite;
                DataKey dataKey = data.GetDataKey(sicite);

                if (dataKey.IsEmpty)
                {
                    Visible = false;
                    return;
                }

                // 默认采用标准查看操作的查看页面
                if (ResponderKey.IsEmpty)
                {
                    BentityAppearance bentityAppearance;
                    if (Service<IBentityAppearanceService>().TryGet(sicite.TargetEntityName, out bentityAppearance))
                    {
                        ResponderKey = bentityAppearance.DetailResponderKey;
                    }
                }

                if (!ResponderKey.IsEmpty)
                {
                    Responder responder = Responder.Get(RunningContext, ResponderKey);
                    ((IEdataLocalizer)responder.GetExtension(RunningContext)).AddParametersTo(RunningContext, dataKey, Parameters);
                }

                string token;
                if (Inquiry.TryGetToken(RunningContext, dataKey, out token))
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