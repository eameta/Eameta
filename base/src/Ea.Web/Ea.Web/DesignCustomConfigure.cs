using Ea.Authorization;
using Ea.Customization;
using Ea.Web.Authorization;
using System.Runtime.InteropServices;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Designers)]
    [GuidAttribute("942c9603-0a10-4a2f-8a6a-064d5b830a18")] //03962c94100a2f4a8a6a064d5b830a18
    public sealed class DesignCustomConfigure : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(DesignCustom.Get(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<DesignCustom>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageTitle = GetString<DesignCustom>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            HtmlA.Create<DesignCustomModify>(RunningContext)
                .SetContent(Formatter.String(Kernel, UsualTextTemplate.Modify0, GetString<DesignCustom>()))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .AppendTo(head.Right);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormGroup(GetString(UsualText.DefaultValue));

            cellPanel.CreateFormTitle(GetPropertyString<DesignCustom>(nameof(DesignCustom.SheetItemColspan)));
            cellPanel.CreateFormContent(HtmlText.EvalResource<DesignCustom>(nameof(DesignCustom.SheetItemColspan)));
        }
    }
}
