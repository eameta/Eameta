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
using Ea.UI;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractBooleanBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Boolean))]
    [XmlSerializable(IgnoreProperties = new string[]{nameof(Controls)})]
    [GuidAttribute("6e5e7f03-9b70-4783-8433-839abfaa316f")] //037f5e6e709b83478433839abfaa316f
    public sealed class BooleanBfieldBadge : AbstractBfieldHtmlContainerElementControl<AbstractBooleanBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public BooleanBfieldBadge(): base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = GetEdata(DataContext);

            BfieldRuntimeAccess runtimeAccess = DataResource.Items.Contains<BentityRuntimeAccess>(DataName) ? DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(Bfield.Name) : null;
            if (runtimeAccess != null && runtimeAccess.IsNone())
            {
                Visible = false;
                return;
            }

            AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);
            AddCss(BgCssNameUtil.GetTextCssName(data.GetBoolean(Bfield.EntityFieldName) ? Bfield.TrueColor : Bfield.FalseColor));
            SetContent(Bfield.Format(RunningContext, data, null));
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);
            AddCss(BgCssNameUtil.GetCssName(Bfield.FalseColor));
            SetContent(Bfield.Format(RunningContext, false, null));
        }
    }
}