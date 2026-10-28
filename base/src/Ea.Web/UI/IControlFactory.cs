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
using Ea.Web.UI.Designable;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public interface IControlFactory
    {
        /// <summary>
        /// 控件工厂针对的控件类型或控件接口类型
        /// </summary>
        Type ControlType { get; }

        /// <summary>
        /// 创建匹配，是否可以创建控件，并插入到目标控件中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions">待创建控件的创建参数</param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions);

        /// <summary>
        /// 插入匹配，是否可以将当前控件插入到目标控件中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="insertionOptions"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, ControlInsertionOptions insertionOptions, Control current);

        /// <summary>
        /// 从当前上下文（插入目标）提取控件默认创建参数
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        void Extract(IRunningContext runningContext, ControlCreationOptions creationOptions);

        /// <summary>
        /// 执行初始化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        /// <param name="current"></param>
        void Initialize(IRunningContext runningContext, ControlCreationOptions creationOptions, Control current);
    }
}
