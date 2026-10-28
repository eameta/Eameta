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
using Ea.Globalization;
using Ea.Web.Data.Appearance;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("2ca68a03-9bd0-4d93-8c17-14ae5368db1b")] //038aa62cd09b934d8c1714ae5368db1b
    sealed class TableCheckBoxColumnDynamicPresence : AbstractDynamicPresence<TableCheckBoxColumn>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, TableCheckBoxColumn root)
        {
            TableCell headCell;
            if (root.Head.Count == 0)
            {
                headCell = new TableCell()
                    .AddCss(TextCssName.TextCenter)
                    .AddStyle(HtmlStyle.Width, 3)
                    .AppendTo<TableCell>(root.Head);
            }
            else
            {
                headCell = root.Head[0].As<TableCell>();
            }

            new EdataChoiceCollector() { CheckBoxName = nameof(IEdataChoice) }
                .AppendTo(headCell.Controls);

            if (designing)
            {
                new TableCell()
                    .AddCss(TextCssName.TextCenter)
                    .Append(new EdataCheckBox() { Name = nameof(IEdataChoice) })
                    .AppendTo(root.Body);
            }
            else
            {
                root.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        new TableCell()
                            .SetGroupIndex(groupIndex)
                            .AddCss(TextCssName.TextCenter)
                            .AppendTo(container)
                            .Append(new EdataCheckBox() { Name = nameof(IEdataChoice) });
                    };
            }
        }
    }
}
