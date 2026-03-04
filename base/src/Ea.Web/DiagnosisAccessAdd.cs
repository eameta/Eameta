using Ea.Authentication;
using Ea.Authorization;
using Ea.Expressive.SystemParameters;
using Ea.Meta;
using Ea.Web.Authorization;
using System;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;

namespace Ea.Web
{
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("16d19303-e17a-4b83-abdd-146c137eb47b")] //0393d1167ae1834babdd146c137eb47b
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class DiagnosisAccessAdd : AbstractPageControl
    {
        HtmlInputString ipInput;
        HtmlInputString commentInput;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Add0, GetString<DiagnosisAccess>());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel panel = OneDimCellPanel.CreateOneGroupForm()
                .AppendTo<OneDimCellPanel>(body.Controls);

            panel.CreateFormTitle(GetPropertyString<DiagnosisAccess>(nameof(DiagnosisAccess.Ip)));
            panel.CreateFormContent(ipInput = new HtmlInputString());

            panel.CreateFormTitle(GetPropertyString<DiagnosisAccess>(nameof(DiagnosisAccess.Comment)));
            panel.CreateFormContent(commentInput = new HtmlInputString());

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.Return)
                .SetContent(GetString(UsualText.Save))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo<HtmlButton>(buttonsBar.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Submit(object sender, ButtonEventArgs e)
        {
            Collect();

            string ipString = ipInput.GetPostBackValue();
            IPAddress iPAddress;
            try
            {
                iPAddress = IPAddress.Parse(ipString);
            }
            catch(Exception ex)
            {
                throw new ValidatingException("IP地址格式错误！", ex);
            }

            string comment = commentInput.GetPostBackValue();

            Program.AddDiagnosisAccess(iPAddress, comment);
        }

    }
}
