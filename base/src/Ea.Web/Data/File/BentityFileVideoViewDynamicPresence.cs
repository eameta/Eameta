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
using System.Runtime.InteropServices;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 表文件视频查看动态布局
    /// </summary>
    [Guid("20eed574-22ad-43fb-80fb-637dcb681f13")] //74d5ee20ad22fb4380fb637dcb681f13
    sealed class BentityFileVideoViewDynamicPresence : AbstractDynamicPresence<BentityFileView>
    {
        /// <summary>
        /// 加载视频查看布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, BentityFileView root)
        {
            root.CssName.Clear();

            BentityFileVideoView videoView = new BentityFileVideoView();
            videoView.AddStyle(HtmlStyle.Width, HtmlStyleValue.HUNDRED_PERCENT);
            videoView.AddStyle(HtmlStyle.MaxWidth, HtmlStyleValue.HUNDRED_PERCENT);
            videoView.AppendTo(root.Controls);
        }
    }
}
