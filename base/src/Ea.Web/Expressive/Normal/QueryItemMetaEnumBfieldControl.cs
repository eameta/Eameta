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

using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.Data.Maintain;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("abb0a303-44e5-414e-a210-af2e3f85fe4f")] //03a3b0abe5444e41a210af2e3f85fe4f
[Product(typeof(MetaEnumBfield))]
[ControlTag(ControlTag.Query)]
public class QueryItemMetaEnumBfieldControl : QueryItemBfieldControl
{
    readonly HtmlSelect<int> select;

    /// <summary>
    /// 
    /// </summary>
    public QueryItemMetaEnumBfieldControl()
    {
        Body.Add(select = new HtmlSelect<int>() { Multiple = true, SortEnable = false, DataActionsBox = true });
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        MetaEnumBfield bfield = QueryItemBfield.Bfield.As<MetaEnumBfield>();
        select.NonselectOptionText = GetString(UsualText.NotTakenBrackets);

        foreach (MetaEnumItem item in bfield.GetItems(RunningContext))
        {
            select.AddOption(item.DisplayName.Get(RunningContext), item.Id);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override Expression GetCurrentCondition()
    {
        int[] values;
        if (!select.TryGetPostBackValue(out values) || values.Length == 0)
        {
            return null;
        }

        if (values.Length == 1)
        {
            return new EqExpression(QueryItemBfield.Variables[0], ValueExpression.Create(values[0]));
        }
        else
        {
            return new InExpression(QueryItemBfield.Variables[0], values);
        }
    }
}
