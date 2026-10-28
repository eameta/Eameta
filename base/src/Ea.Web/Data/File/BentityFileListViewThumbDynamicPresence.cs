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
using Ea.Data.FileStoring;
using Ea.Globalization;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [Guid("023d6d03-5c8b-4dca-a268-f603eeb31fb7")] //036d3d028b5cca4da268f603eeb31fb7
    sealed class BentityFileListViewThumbDynamicPresence : AbstractDynamicPresence<BentityFileListView>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, BentityFileListView root)
        {
            root.AddCss(FileControlCssName.FileListThumb);

            BentityFileBentitySpec bentityFileSpecification = runningContext.Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();

            Repeater repeater = new Repeater();
            if (designing)
            {
                HtmlFigure figure = new HtmlFigure().AppendTo<HtmlFigure>(new RepeaterItem().AppendTo(repeater.Controls).Controls);
                LoadList(runningContext, bentityFileSpecification, figure);
            }
            else
            {
                repeater.ItemGroupCreate += delegate (ControlCollection container, int groupIndex)
                {
                    HtmlFigure figure = new HtmlFigure().AppendTo<HtmlFigure>(new RepeaterItem(groupIndex).AppendTo(container).Controls);
                    LoadList(runningContext, bentityFileSpecification, figure);
                };
            }

            repeater.AppendTo(root.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentityFileSpecification"></param>
        /// <param name="figure"></param>
        private void LoadList(IRunningContext runningContext, BentityFileBentitySpec bentityFileSpecification, HtmlFigure figure)
        {
            figure.AddCss(HtmlFigureCssName.Figure);

            ControlCollection container = figure.Controls;

            FileThumb image = new FileThumb();
            image.EntityName = bentityFileSpecification.EntityName;
            image.AddCss(ImageCssName.ImgThumbnail);
            container.Add(image);
            image.EnableViewer = false;
            image.Width = 128;
            image.Height = 128;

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
