using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.FileStoring;
using Ea.Globalization;
using Ea.Web.Data.File;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("57126d03-91d8-4678-b091-fad1540e4868")] //036d1257d8917846b091fad1540e4868
    sealed class FileListBfieldViewDynamicPresence : AbstractDynamicPresence<FileListBfieldView>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, FileListBfieldView root)
        {
            AbstractFileListBfield bfield = runningContext.Service<IBentityService>().Get(root.EntityName).Get(root.BfieldName).As<AbstractFileListBfield>();
            BentityFileBentitySpec bentityFileSpecification = runningContext.Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();

            HtmlUl ul = new HtmlUl(true).AddCss(TypographyCssName.ListUnstyled).As<HtmlUl>();

            if (designing)
            {
                HtmlLi li = new HtmlLi() { IsRepeatable = true }.AppendTo<HtmlLi>(ul.Controls);
                LoadList(runningContext, bfield, bentityFileSpecification, li.Controls);
            }
            else
            {
                ul.ItemGroupCreate += delegate (ControlCollection container, int groupIndex)
                {
                    HtmlLi li = new HtmlLi(groupIndex).AppendTo<HtmlLi>(container);
                    LoadList(runningContext, bfield, bentityFileSpecification, li.Controls);
                };
            }

            ul.AppendTo(root.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileListBfield"></param>
        /// <param name="bentityFileSpecification"></param>
        /// <param name="container"></param>
        private void LoadList(IRunningContext runningContext, AbstractFileListBfield fileListBfield, BentityFileBentitySpec bentityFileSpecification, ControlCollection container)
        {
            BfieldText fileNameView = new BfieldText();
            fileNameView.EntityName = bentityFileSpecification.EntityName;
            fileNameView.BfieldName = bentityFileSpecification.NameBfieldName;
            BfieldText fileExtensionView = new BfieldText();
            fileExtensionView.EntityName = bentityFileSpecification.EntityName;
            fileExtensionView.BfieldName = bentityFileSpecification.ExtensionBfieldName;
            container.Add(Control.Create<HtmlSpan>(fileNameView, fileExtensionView).AddCss("file-name"));

            BfieldText fileSizeView = new BfieldText();
            fileSizeView.EntityName = bentityFileSpecification.EntityName;
            fileSizeView.BfieldName = bentityFileSpecification.SizeBfieldName;
            container.Add(Control.Create<HtmlSpan>(fileSizeView).AddCss("file-size"));

            container.Add(new FileViewHyperlink().SetContent(new EnumText(UsualText.View)).AddCss("view"));

            container.Add(new FileDownloadHyperlink().SetContent(new EnumText(UsualText.Download)).AddCss("download"));
        }
    }
}
