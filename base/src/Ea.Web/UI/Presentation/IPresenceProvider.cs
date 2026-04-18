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
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 布局提供器接口
    /// </summary>
    public interface IPresenceProvider
    {
        /// <summary>
        /// 计算与指定根控件的匹配，并返回匹配结果
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root">根控件</param>
        /// <returns></returns>
        MatchLevel Match(IRunningContext runningContext, Control root);

        /// <summary>
        /// 创建布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root">根控件</param>
        void Create(IRunningContext runningContext, Control root);
    }
}
