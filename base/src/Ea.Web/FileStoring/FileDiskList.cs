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

using Ea.Authorization;
using Ea.Data;
using Ea.FileStoring;
using Ea.Web.Authorization;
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
    /// 文件区配置
    /// </summary>
    [SystemRoleAdd(SystemRoles.SuperAdministrators)]
    [GuidAttribute("0b9f7703-371b-4cde-b921-ba27f0b8409c")] //03779f0b1b37de4cb921ba27f0b8409c
    public class FileDiskList: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            List<FileDisk> disks = new List<FileDisk>() { FileDisk.Default };
            disks.AddRange(Service<IFileDiskService>().FileDisks);
            current.SetMulti(disks);

            List<FileDiskCustom> customs = disks.ConvertAll(disk => disk.GetCustom(RunningContext));
            current.SetMulti(customs);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<FileDisk>().AddMulti<FileDiskCustom>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            Table grid = Table.CreateFirst();
            body.Controls.Add(grid);
            grid.ColumnDisplayName<FileDisk>(GetString(UsualText.DisplayName), null);
            grid.ColumnEval<FileDisk>(GetPropertyString<FileDisk>(nameof(FileDisk.Key)), nameof(FileDisk.Key)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnEvalResource<FileDiskCustom>(GetString(UsualText.Type), null);
            grid.ColumnWith<DetailHyperlink>(GetString(UsualText.Detail), null).AddAllCss(TextCssName.TextCenter);
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class DetailHyperlink: AbstractHtmlA
        {
            /// <summary>
            /// 
            /// </summary>
            protected override void PreRendering()
            {
                base.PreRendering();

                FileDiskCustom custom = DataContext.Get<FileDisk>().GetCustom(RunningContext);

                Type responderType;
                if (AbstractFileDiskCustomDetail.GetFactory(Kernel).TryFind(custom.GetType(), out responderType))
                {
                    SetResponder(responderType);
                    AddParameter(AbstractFileDiskCustomDetail.PARAM_KEY, custom.Key);
                    SetContent(GetString(UsualText.Detail));
                }
                else
                {
                    Visible = false;
                }
            }
        }
    }
}
