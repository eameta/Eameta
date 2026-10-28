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
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("744f8b03-2ba8-4b13-b383-3b3ba0e9f8c4")] //038b4f74a82b134bb3833b3ba0e9f8c4
public sealed class QueryStringFillingNormalItem: QueryStringFillingItem
{
    /// <summary>
    /// 
    /// </summary>
    public Expression Value
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="nameValues"></param>
    protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext, NameObjectCollection nameValues)
    {
        object value = Value.Evaluate(runningContext, expressionContext, typeof(object));
        nameValues.Add(Name, value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
    {
        return Value?.GetDisplayPlain(runningContext, Parent.ExpressionResource);
    }
}
