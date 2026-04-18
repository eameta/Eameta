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

using Ea.Data;
using Ea.Web.Appearance;
using Ea.Web.Data;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [DataItemResourceRequirement(typeof(WritablePagingInfo))]
    [GuidAttribute("09369d03-6710-4193-b2b8-b86650579d21")] //039d360910679341b2b8b86650579d21
    public sealed class PaginationNav: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public PaginationNav(): base(HtmlTag.Nav)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        public static SnippetPresence CreateSnippetPresence(IRunningContext runningContext, string comment)
        {
            SnippetPresence snippetPresence = new SnippetPresence();
            snippetPresence.Key = new SnippetPresenceKey(Comb.NewComb());
            snippetPresence.ModuleId = Module.Unknow.Id;
            snippetPresence.RootControlType = typeof(PaginationNav);
            snippetPresence.DataResourceDeclaration = new DataResourceDeclaration();
            // 分页参数
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(WritablePagingInfo),
                ItemKey = string.Empty
            });
            // 批量选择
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(BatchChoice),
                ItemKey = string.Empty
            });
            snippetPresence.ModelComment = comment;

            // 生成根控件并设置动态布局
            PaginationNav root = snippetPresence.CreateRoot(runningContext)
                .SetDynamicPresence(runningContext.Kernel.GetTypeId<PaginationNavDynamicPresence>())
                .As<PaginationNav>();

            snippetPresence.Content.SetRoot(runningContext.Kernel, root);

            return snippetPresence;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SnippetPresenceKey EnsureSnippetPresenceKey([DisallowNull] IRunningContext runningContext)
        {
            return ApplicationAppearance.GetInstance(runningContext).EnsurePaginationNavPresenceKey(runningContext);
        }
    }
}
