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

using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 控件变化器应实现的接口
    /// </summary>
    public interface IControlWizard
    {
        /// <summary>
        /// 支持的控件类型
        /// </summary>
        Type[] ControlTypes { get; }

        /// <summary>
        /// 控件是否匹配
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetControl"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, Control targetControl);

        /// <summary>
        /// 高级设置页面类型
        /// </summary>
        Type AdvancePage { get; }

        /// <summary>
        /// 执行变化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetControl"></param>
        void Execute(IRunningContext runningContext, Control targetControl);
    }
}
