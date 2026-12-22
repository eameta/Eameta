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
using Ea.Data.FileStoring;
using Ea.Web.Appearance;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Entity)]
    [Children]
    [XmlSerializable]
    [Guid("849f9e03-554d-427d-9ce6-20f335c91334")] //039e9f844d557d429ce620f335c91334
    public sealed class BentityFileView : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityFileView(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            // 表文件实体未创建时无法生成内置自定义控件
            if (!BentitySpec.IsValid<BentityFileBentitySpec>(runningContext))
            {
                return;
            }

            // 同时生成普通版、缩略图版与视频版，方便设计时在“自定义控件”里直接选择
            ApplicationAppearance appearance = ApplicationAppearance.GetInstance(runningContext);
            appearance.EnsureBentityFileViewPresenceKey(runningContext);
            appearance.EnsureBentityFileThumbPresenceKey(runningContext);
            appearance.EnsureBentityFileVideoPresenceKey(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Visible = DataContext.Get<Edata>().Id != Comb.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="isThumb"></param>
        /// <param name="comment"></param>
        /// <param name="id">自定义控件标识，为空时自动生成</param>
        /// <returns></returns>
        public static SnippetPresence CreateSnippetPresence(IRunningContext runningContext, bool isThumb, string comment, Comb id = default)
        {
            Comb dynamicPresence = isThumb
                ? runningContext.Kernel.GetTypeId<BentityFileThumbViewDynamicPresence>()
                : runningContext.Kernel.GetTypeId<BentityFileViewDynamicPresence>();
            return CreateSnippetPresenceCore(runningContext, dynamicPresence, comment, id);
        }

        /// <summary>
        /// 创建表文件视频查看的自定义控件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="comment"></param>
        /// <param name="id">自定义控件标识，为空时自动生成</param>
        /// <returns></returns>
        public static SnippetPresence CreateVideoSnippetPresence(IRunningContext runningContext, string comment, Comb id = default)
        {
            return CreateSnippetPresenceCore(runningContext, runningContext.Kernel.GetTypeId<BentityFileVideoViewDynamicPresence>(), comment, id);
        }

        /// <summary>
        /// 创建表文件查看的自定义控件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dynamicPresence"></param>
        /// <param name="comment"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private static SnippetPresence CreateSnippetPresenceCore(IRunningContext runningContext, Comb dynamicPresence, string comment, Comb id)
        {
            SnippetPresence snippetPresence = new SnippetPresence();
            snippetPresence.Key = new SnippetPresenceKey(id.IsEmpty ? Comb.NewComb() : id);
            snippetPresence.ModuleId = Module.Unknow.Id;
            snippetPresence.RootControlType = typeof(BentityFileView);
            snippetPresence.DataResourceDeclaration = new DataResourceDeclaration();

            // 表文件
            BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(Edata),
                ItemKey = string.Empty,
                SpecKey = MetaUtil.BuildKey(bentitySpec.Bentity)
            });
            snippetPresence.ModelComment = comment;

            // 生成根控件并设置动态布局
            BentityFileView root = snippetPresence.CreateRoot(runningContext)
                .SetDynamicPresence(dynamicPresence)
                .As<BentityFileView>();

            snippetPresence.Content.SetRoot(runningContext.Kernel, root);

            return snippetPresence;
        }
    }
}
