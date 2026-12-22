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

using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal static class WorkflowExtensions
    {
        /// <summary>
        /// 获取数据的布局
        /// </summary>
        /// <param name="workflow"></param>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SnippetPresence GetDataPresence(this Workflow workflow, IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            SnippetPresenceKey presenceKey = new SnippetPresenceKey(workflow.PresenceId);

            Presence snippetPresence;
            if (!presenceKey.TryGet(runningContext, out snippetPresence))
            {
                snippetPresence = CreatePresence(workflow, runningContext, presenceKey, null);
            }

            return (SnippetPresence)snippetPresence;
        }

        /// <summary>
        /// 获取执行用数据布局
        /// </summary>
        /// <param name="workflow"></param>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SnippetPresence GetDataPresence4Executing(this Workflow workflow, IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            SnippetPresenceKey presenceKey = new SnippetPresenceKey(workflow.ExecutingPresenceId);

            Presence snippetPresence;
            if (!presenceKey.TryGet(runningContext, out snippetPresence))
            {
                if (workflow.EnableExecutingPresence)
                {
                    // 生成执行用布局
                    snippetPresence = CreatePresence(workflow, runningContext, presenceKey, "执行");
                }
                else
                {
                    // 没有执行用布局时，降级为普通布局
                    snippetPresence = GetDataPresence(workflow, runningContext);
                }
            }

            return (SnippetPresence)snippetPresence;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="workflow"></param>
        /// <param name="runningContext"></param>
        /// <param name="presenceKey"></param>
        /// <param name="appendixComment"></param>
        /// <returns></returns>
        internal static SnippetPresence CreatePresence(this Workflow workflow, IRunningContext runningContext, SnippetPresenceKey presenceKey, string appendixComment)
        {
            SnippetPresence snippetPresence = new SnippetPresence();
            snippetPresence.Key = presenceKey;
            snippetPresence.ModuleId = workflow.Bentity.ModuleId;
            snippetPresence.RootControlType = typeof(WorkflowInstanceDataPanel);
            string commentBase = $"流程表单-{workflow.Bentity.DisplayName.Get(runningContext)}";
            if (string.IsNullOrEmpty(appendixComment))
            {
                snippetPresence.ModelComment = commentBase;
            }
            else
            {
                snippetPresence.ModelComment = $"{commentBase}-{appendixComment}";
            }

            WorkflowInstanceDataPanel root = new WorkflowInstanceDataPanel();
            root.WorkflowId = workflow.Id;

            HtmlFieldset fieldset = new HtmlFieldset()
                .AddTitle(new BentityDisplayNameText() { EntityName = workflow.EntityName })
                .AddCss(FieldsetCssName.Normal)
                .AppendTo<HtmlFieldset>(root.Controls);

            FormPanel sheet;
            fieldset.Body.Add(sheet = new FormPanel());

            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(workflow.Bentity.EntityName);
            EdataSheetDynamicPresence dynamicPresence = (EdataSheetDynamicPresence)DynamicPresenceManager.GetInstance(runningContext.Kernel).GetDynamicPresence(Util.GetTypeFixedId(typeof(EdataSheetViewDynamicPresence)));
            dynamicPresence.LoadWithAppearance(runningContext, true, root, sheet, bentityAppearance.DefaultSheet, (IEdataSheetDynamicPresenceListener)null);

            snippetPresence.Content.SetRoot(runningContext.Kernel, root);

            runningContext.Transact(MetaUtil.CommentNew(runningContext, snippetPresence), MetaUtil.CreateSetCommand(snippetPresence));

            return snippetPresence;
        }
    }
}
