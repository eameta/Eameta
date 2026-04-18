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

using Ea.Extensive;
using Ea.FileStoring;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(LocalFileDiskCustom))]
    [GuidAttribute("c19d7703-37ef-41ea-866e-8e12a278b40a")] //03779dc1ef37ea41866e8e12a278b40a
    sealed class LocalFileDiskCustomModify: AbstractFileDiskCustomModify<LocalFileDiskCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<LocalFileDiskCustom>(nameof(LocalFileDiskCustom.BufferSize)));
            cellPanel.CreateFormContent(new PropertyInt32Input<LocalFileDiskCustom>(nameof(LocalFileDiskCustom.BufferSize)),
                new HtmlDiv().SetContent(GetPropertyRes<LocalFileDiskCustom>(nameof(LocalFileDiskCustom.BufferSize), string.Empty)).AddCss(FormCssName.FormText));
        }
    }
}
