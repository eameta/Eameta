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

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式资源提供器，用于对当前的表达式资源进行补充
    /// </summary>
    public interface IExpressionResourceProvider
    {
        /// <summary>
        /// 变量源资源提供器
        /// </summary>
        IVariableSourceResourceProvider VariableSources { get; }

        /// <summary>
        /// 参数资源提供器
        /// </summary>
        IParameterResourceProvider Parameters { get; }

        /// <summary>
        /// 是否已初始化
        /// </summary>
        bool Initialized { get; }

        /// <summary>
        /// 执行初始化
        /// </summary>
        /// <param name="runningContext"></param>
        IExpressionResourceProvider Initialize(IRunningContext runningContext);
    }
}
