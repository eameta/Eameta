using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.Mold;
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("ecd67403-a562-4e13-af81-3f14de929799")] //0374d6ec62a5134eaf813f14de929799
    public sealed class My : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            Principal principal = Principal.Current;
            current.Set(principal);
            current.Set(principal.Identity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Principal>().Add<Identity>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm()
                .AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<Identity>(nameof(Identity.Id)));
            cellPanel.CreateFormContent(HtmlText.Eval<Identity>(nameof(Identity.Id)));

            cellPanel.CreateFormTitle(GetPropertyString<Identity>(nameof(Identity.LoginableId)));
            cellPanel.CreateFormContent(HtmlText.Eval<Identity>(nameof(Identity.LoginableId)));

            cellPanel.CreateFormTitle(GetPropertyString<Identity>(nameof(Identity.IsAuthenticated)));
            cellPanel.CreateFormContent(HtmlText.Boolean<Identity>(nameof(Identity.IsAuthenticated)));

            cellPanel.CreateFormTitle(GetPropertyString<Identity>(nameof(Identity.Client)));
            cellPanel.CreateFormContent(HtmlText.Eval<Identity>(nameof(Identity.Client)));

            cellPanel.CreateFormTitle(GetPropertyString<Identity>(nameof(Identity.ActiveTime)));
            cellPanel.CreateFormContent(HtmlText.Eval<Identity>(nameof(Identity.ActiveTime)));

            cellPanel.CreateFormTitle(GetPropertyString<Identity>(nameof(Identity.UserKey)));
            cellPanel.CreateFormContent(HtmlText.Eval<Identity>(nameof(Identity.UserKey)));

            cellPanel.CreateFormTitle(GetPropertyString<Principal>(nameof(Principal.AdditionalRoles)));
            cellPanel.CreateFormContent(HtmlText.EvalResource<Principal>(nameof(Principal.AdditionalRoles)));

            cellPanel.CreateFormTitle("IP");
            cellPanel.CreateFormContent(new HtmlText(Request.Client.Ip.ToString()));

            cellPanel.CreateFormTitle("Host");
            cellPanel.CreateFormContent(new HtmlText(Request.Raw.Host));

            cellPanel.CreateFormTitle("Stopwatch.IsHighResolution");
            cellPanel.CreateFormContent(new HtmlText(Stopwatch.IsHighResolution.ToString()));

            cellPanel.CreateFormTitle("Stopwatch.Frequency");
            cellPanel.CreateFormContent(new HtmlText(Stopwatch.Frequency.ToString()));

            cellPanel.CreateFormTitle("TimeSpan.TicksPerSecond");
            cellPanel.CreateFormContent(new HtmlText(TimeSpan.TicksPerSecond.ToString()));

            cellPanel.CreateFormTitle("PreciseNow");
            cellPanel.CreateFormContent(new HtmlText(DateTimeUtil.PreciseNow().ToString()));

            cellPanel.CreateFormTitle("PreciseNowUtc");
            cellPanel.CreateFormContent(new HtmlText(DateTimeUtil.PreciseNowUtc().ToString()));
        }
    }
}