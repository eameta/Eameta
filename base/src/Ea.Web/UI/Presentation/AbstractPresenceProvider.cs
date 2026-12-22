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
using System.Text;
using Ea.Design;
using Ea.Globalization;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPresenceProvider : IPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        MatchLevel IPresenceProvider.Match(IRunningContext runningContext, Control root)
        {
            return Match(runningContext, root);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected abstract MatchLevel Match(IRunningContext runningContext, Control root);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        void IPresenceProvider.Create(IRunningContext runningContext, Control root)
        {
            Create(runningContext, root);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected abstract void Create(IRunningContext runningContext, Control root);

        /// <summary>
        /// 创建承载表单布局片段的布局根控件
        /// <para>
        /// 布局根固定为新 Sheet；片段实际根为 FormPanel（历史表单）时，在 Sheet 内再包一层 FormPanel 并由它引用片段。
        /// Presence.Load 要求宿主类型与内容根类型一致，因此不能把旧片段的 FormPanel 内容直接加载到 Sheet 上。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="presenceKey"></param>
        /// <param name="referencingControl">真正引用片段布局的控件（DataResourceMapping 应加在它上面）</param>
        /// <returns>布局根控件</returns>
        protected static Control CreateFormRoot(IRunningContext runningContext, SnippetPresenceKey presenceKey, out Control referencingControl)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(presenceKey), presenceKey);

            Kernel kernel = runningContext.Kernel;
            SnippetPresence presence = (SnippetPresence)presenceKey.Get(runningContext);
            Type rootType = presence.GetContentRootType(kernel);
            ControlAnatomyPool pool = ControlAnatomy.GetPool(kernel);

            Sheet sheet = (Sheet)pool.Get(typeof(Sheet)).Create(kernel);
            if (rootType == null || rootType == typeof(Sheet))
            {
                // 新表单：布局根自身引用片段
                sheet.SetReferencingPresence(presenceKey);
                referencingControl = sheet;
            }
            else if (rootType == typeof(FormPanel))
            {
                // 历史表单：内容根是 FormPanel，由内层 FormPanel 引用片段，外层 Sheet 统一布局根
                FormPanel formPanel = (FormPanel)pool.Get(typeof(FormPanel)).Create(kernel);
                formPanel.SetReferencingPresence(presenceKey);
                sheet.Controls.Add(formPanel);
                referencingControl = formPanel;
            }
            else
            {
                // 其它类型（表单片段理论上不会出现）：按实际类型创建并直接返回
                Control actual = pool.Get(rootType).Create(kernel);
                actual.SetReferencingPresence(presenceKey);
                referencingControl = actual;
                return actual;
            }

            return sheet;
        }
    }
}
