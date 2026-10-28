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
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IParameter
    {
        /// <summary>
        /// 参数名（作用域内唯一）
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 参数分类
        /// </summary>
        ParameterType ParameterType { get; }

        /// <summary>
        /// 数据类型
        /// </summary>
        Type Type { get; }

        /// <summary>
        /// 是否是全局参数
        /// </summary>
        bool IsGlobal { get; }

        /// <summary>
        /// 友好参数名（存储时不建议使用）
        /// </summary>
        string FriendlyName { get; }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        DataType GetDataType(IRunningContext runningContext);

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        object GetValue(IRunningContext runningContext, ExpressionContext expressionContext);

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDisplayName(IRunningContext runningContext);
    }
}
