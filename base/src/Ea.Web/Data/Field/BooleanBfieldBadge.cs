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
    [DataControlDescription(DataControlTargets.View, typeof(BooleanBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Boolean))]
    [XmlSerializable(IgnoreProperties = new string[]{nameof(Controls)})]
    [GuidAttribute("6e5e7f03-9b70-4783-8433-839abfaa316f")] //037f5e6e709b83478433839abfaa316f
    public sealed class BooleanBfieldBadge : AbstractBfieldHtmlContainerElementControl<BooleanBfield>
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