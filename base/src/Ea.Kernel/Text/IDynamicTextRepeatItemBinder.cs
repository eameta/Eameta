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

using Ea.Expressive;

namespace Ea.Text
{
    /// <summary>
    /// 动态文本重复项绑定器（为 foreach 重复片段中的每个数据项创建表达式上下文）
    /// </summary>
    /// <remarks>
    /// 实现类应提供公共无参构造函数，由
    /// <c>kernel.Extension.SimpleClass(typeof(IDynamicTextRepeatItemBinder))</c> 发现。
    /// 返回空引用表示不处理该项，由后续绑定器或默认绑定处理。
    /// </remarks>
    public interface IDynamicTextRepeatItemBinder
    {
        /// <summary>
        /// 创建重复项的表达式上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent">外层表达式上下文</param>
        /// <param name="itemName">重复项变量名</param>
        /// <param name="tableName">foreach 标签中指定的表名（可能为空）</param>
        /// <param name="item">当前重复项</param>
        /// <returns>返回空引用表示不处理该项</returns>
        ExpressionContext CreateItemContext(IRunningContext runningContext, ExpressionContext parent, string itemName, string tableName, object item);
    }
}
