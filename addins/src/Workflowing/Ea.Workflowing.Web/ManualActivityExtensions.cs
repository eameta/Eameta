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
    internal static class ManualActivityExtensions
    {
        /// <summary>
        /// 获取节点的数据布局，根据设置依次降级
        /// </summary>
        /// <param name="manualActivity"></param>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SnippetPresence GetDataPresence4Executing(this ManualActivity manualActivity, IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (!manualActivity.IsSpeicalPresence)
            {
                // 无特殊布局时，采用流程的执行用布局
                return manualActivity.Parent.GetDataPresence4Executing(runningContext);
            }

            SnippetPresenceKey presenceKey = new SnippetPresenceKey(manualActivity.Id);
            Presence snippetPresence;
            if (!presenceKey.TryGet(runningContext, out snippetPresence))
            {
                // 生成执行用布局
                snippetPresence = manualActivity.Parent.CreatePresence(runningContext, presenceKey, manualActivity.DisplayName.Get(runningContext));
            }

            return (SnippetPresence)snippetPresence;
        }
    }
}
