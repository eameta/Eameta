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

using Ea.Web;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式模式，用于提供友好的表达式编辑功能
    /// </summary>
    public interface IExpressionPattern
    {
        /// <summary>
        /// 支持的表达式类型集合（用于快速排除不匹配模式，提高匹配效率）
        /// </summary>
        IEnumerable<Type> SupportTypes { get; }

        /// <summary>
        /// 指定表达式是否匹配当前模式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression);

        /// <summary>
        /// 写入Html格式的友好文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, HtmlWriter writer);

        /// <summary>
        /// 写入友好文本（无格式）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, StringWriter writer);
    }
}
