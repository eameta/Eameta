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
using Ea.Meta;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("24458b03-8856-4ed1-80c5-b1c575577f9c")] //038b45245688d14e80c5b1c575577f9c
public sealed class QueryStringFilling : SecondaryMetaModel, IXmlIgnoreDynamic
{
    private QueryStringFillingItemCollection items;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public string PropertyName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public bool IsEmpty
    {
        get => Items.Count == 0;
    }

    /// <summary>
    /// 
    /// </summary>
    bool IXmlIgnoreDynamic.IsXmlIgnore
    {
        get => IsEmpty;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public ResponderKey ResponderKey
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public QueryStringFillingItemCollection Items
    {
        get => items ??= new QueryStringFillingItemCollection(this);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="nameValues"></param>
    public void Execute(IRunningContext runningContext, ExpressionContext expressionContext, NameObjectCollection nameValues)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);
        ArgumentValidation.CheckNull(nameof(nameValues), nameValues);

        foreach(QueryStringFillingItem fillingItem in Items)
        {
            if (!Expression.IsNullOrEmpty(fillingItem.Precondition)
                && fillingItem.Precondition.Evaluate<bool>(runningContext, expressionContext))
            {
                continue;
            }

            fillingItem.Execute(runningContext, expressionContext, nameValues);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(PropertyName);
    }
}
