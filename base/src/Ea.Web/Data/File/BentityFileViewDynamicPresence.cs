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
    [Guid("e10a6d03-2db3-43f4-9b7f-bfb2a950fc38")] //036d0ae1b32df4439b7fbfb2a950fc38
    sealed class BentityFileViewDynamicPresence : AbstractDynamicPresence<BentityFileView>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, BentityFileView root)
        {
            root.CssName.Clear();
            root.AddCss(FileControlCssName.FileView);

            BentityFileBentitySpec bentityFileSpecification = runningContext.Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();

            BfieldText fileNameView = new BfieldText();
            fileNameView.EntityName = bentityFileSpecification.EntityName;
            fileNameView.BfieldName = bentityFileSpecification.NameBfieldName;
            BfieldText fileExtensionView = new BfieldText();
            fileExtensionView.EntityName = bentityFileSpecification.EntityName;
            fileExtensionView.BfieldName = bentityFileSpecification.ExtensionBfieldName;
            root.Controls.Add(Control.Create<HtmlSpan>(fileNameView, fileExtensionView).AddCss("file-name"));

            BfieldText fileSizeView = new BfieldText();
            fileSizeView.EntityName = bentityFileSpecification.EntityName;
            fileSizeView.BfieldName = bentityFileSpecification.SizeBfieldName;
            root.Controls.Add(Control.Create<HtmlSpan>(fileSizeView).AddCss("file-size"));

            FileDownloadHyperlink downloadHyperlink = new FileDownloadHyperlink();
            downloadHyperlink.AddCss("download");
            root.Controls.Add(new FileDownloadHyperlink().SetContent(new EnumText(UsualText.Download)).AddCss("download"));
        }
    }
}
