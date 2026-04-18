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
using Ea.Globalization;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [Guid("dd3c6d03-08a3-445d-ab5b-a1af514dd084")] //036d3cdda3085d44ab5ba1af514dd084
    sealed class BentityFileThumbViewDynamicPresence : AbstractDynamicPresence<BentityFileView>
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
            root.AddCss(FileControlCssName.FileThumb);

            FileThumb fileImage = new FileThumb();
            fileImage.AddCss(ImageCssName.ImgFluid, BorderCssName.Rounded1, BorderCssName.Border);
            fileImage.EnableViewer = true;
            fileImage.Width = 128;
            fileImage.Height = 128;
            fileImage.AddDataBinding((dataContext, control ) =>
            {
                if (!dataContext.Contains<IImageBfield>())
                {
                    return;
                }

                /*
                IImageBfield imageBfield = dataContext.Get<IImageBfield>();
                FileThumb fi = control.As<FileThumb>();
                if (root.Inline)
                {
                    fi.SetWidth(imageBfield.ImageThumbDisplayWidth)
                        .SetHeight(imageBfield.ImageThumbDisplayHeight);
                }
                else
                {
                    fi.SetWidth(imageBfield.ImageDisplayWidth)
                        .SetHeight(imageBfield.ImageDisplayHeight);
                }*/
            });
            fileImage.AppendTo(root.Controls);

            if (designing)
            {
                /*
                IImageBfield bfield = runningContext.Service<IBentityService>().Get(root.EntityName).Get(root.BfieldName) as IImageBfield;
                if (bfield != null)
                {
                    if (root.Inline)
                    {
                        fileImage.SetWidth(bfield.ImageThumbDisplayWidth)
                            .SetHeight(bfield.ImageThumbDisplayHeight);
                    }
                    else
                    {
                        fileImage.SetWidth(bfield.ImageDisplayWidth)
                            .SetHeight(bfield.ImageDisplayHeight);
                    }
                }*/
            }
        }
    }
}
