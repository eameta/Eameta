using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Customization;
using Ea.Meta;
using Ea.Web;
using Ea.Web.UI;

namespace Ea.Web.Customization
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("773c7f03-7c67-4d70-81ad-8d59d1276cdb")] //037f3c77677c704d81ad8d59d1276cdb
    public sealed class CustomItemModify: AbstractCustomItemPage
    {
        private HtmlTextArea contentEdit;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Modify0, GetString<CustomItem>());
            EnsureChildControls();

            CustomItem customItem = DataContext.Get<CustomItem>();
            contentEdit.InitialValue = customItem.Content;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<CustomItem>(UsualProperty.PATH));
            cellPanel.CreateFormContent(HtmlText.Eval<CustomItem>(UsualProperty.PATH));

            cellPanel.CreateFormTitleTop(GetPropertyString<CustomItem>(UsualProperty.CONTENT));
            cellPanel.CreateFormContent((contentEdit = new HtmlTextArea()).AddStyle(HtmlStyle.Height, 50));

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.Save));
            bottom.Right.Add(button);
            button.Submit += Submit;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Submit(object sender, ButtonEventArgs args)
        {
            CustomItem customItem = DataContext.Get<CustomItem>();
            customItem.Content = contentEdit.GetPostBackValue();
            Transact($"Delete custom item \"{customItem.Path}\".", trc => {
                trc.Actuator<CustomAccessObject>().Set(customItem);
                trc.Service<ICustomService>().RemoveCache(customItem.Path);
            });
        }
    }
}
