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
    [GuidAttribute("023d6d03-5c8b-4dca-a268-f603eeb31fb7")] //036d3d028b5cca4da268f603eeb31fb7
    sealed class FileListBfieldViewThumbDynamicPresence : AbstractDynamicPresence<FileListBfieldView>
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

            Repeater repeater = new Repeater();
            if (designing)
            {
                HtmlFigure figure = new HtmlFigure().AppendTo<HtmlFigure>(new RepeaterItem().AppendTo(repeater.Controls).Controls);
                LoadList(runningContext, bfield, bentityFileSpecification, figure);
            }
            else
            {
                repeater.ItemGroupCreate += delegate (ControlCollection container, int groupIndex)
                {
                    HtmlFigure figure = new HtmlFigure().AppendTo<HtmlFigure>(new RepeaterItem(groupIndex).AppendTo(container).Controls);
                    LoadList(runningContext, bfield, bentityFileSpecification, figure);
                };
            }

            repeater.AppendTo(root.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileListBfield"></param>
        /// <param name="bentityFileSpecification"></param>
        /// <param name="figure"></param>
        private void LoadList(IRunningContext runningContext, AbstractFileListBfield fileListBfield, BentityFileBentitySpec bentityFileSpecification, HtmlFigure figure)
        {
            figure.AddCss(HtmlFigureCssName.Figure);

            ControlCollection container = figure.Controls;

            FileThumb image = new FileThumb();
            image.EntityName = bentityFileSpecification.EntityName;
            image.AddCss(ImageCssName.ImgThumbnail);
            container.Add(image);

            HtmlFigcaption figcaption = new HtmlFigcaption().AddCss(HtmlFigureCssName.FigureCaption, TextCssName.TextCenter, TextCssName.TextTruncate).AppendTo<HtmlFigcaption>(container);

            BfieldText fileNameView = new BfieldText();
            fileNameView.EntityName = bentityFileSpecification.EntityName;
            fileNameView.BfieldName = bentityFileSpecification.NameBfieldName;
            BfieldText fileExtensionView = new BfieldText();
            fileExtensionView.EntityName = bentityFileSpecification.EntityName;
            fileExtensionView.BfieldName = bentityFileSpecification.ExtensionBfieldName;

            FileDownloadHyperlink downloadHyperlink = new FileDownloadHyperlink();
            downloadHyperlink.AddCss("download");
            figcaption.Controls.Add(downloadHyperlink.Append(fileNameView, fileExtensionView));
        }
    }
}
