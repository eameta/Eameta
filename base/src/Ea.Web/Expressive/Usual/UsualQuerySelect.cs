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

using Ea.Data.Expressive;
using Ea.Data.Expressive.Usual;
using Ea.Expressive;
using Ea.Web.UI;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Expressive.Usual;

/// <summary>
/// 常用查询选择
/// </summary>
public sealed class UsualQuerySelect: AbstractHtmlSelect<Comb>, IEntityControl
{
    private bool binded;

    /// <summary>
    /// 
    /// </summary>
    public UsualQuerySelect()
    {
        SetNonselectValue(Comb.Empty);
        IsPostBackOnChanged = true;
    }

    /// <summary>
    /// 
    /// </summary>
    public string EntityName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();
        EnsureBindOptions();
    }

    /// <summary>
    /// 
    /// </summary>
    private void EnsureBindOptions()
    {
        if (binded)
        {
            return;
        }

        binded = true;
        NonselectOptionEnable = true;
        NonselectOptionText = GetString(UsualText.NotTakenBrackets);

        foreach (UsualQuery usualQuery in Service<IUsualQueryService>().GetAll(EntityName))
        {
            AddOption(usualQuery.DisplayName.Get(RunningContext), usualQuery.Id);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="prodromal"></param>
    protected override sealed void CollectControl(bool prodromal)
    {
        QueryConditions queryConditions = DataContext.Get<QueryConditions>();

        QueryOrders queryOrders = null;
        if (DataResource.Items.Contains<QueryOrders>() && DataContext.Contains<QueryOrders>())
        {
            queryOrders = DataContext.Get<QueryOrders>();
        }

        EnsureBindOptions();

        // 当前条件
        Comb usualQueryId = GetCurrentValue();
        if (!usualQueryId.IsEmpty)
        {
            UsualQuery usualQuery = Service<IUsualQueryService>().Get(usualQueryId);
            queryConditions.Conditions.Add(UniqueId, usualQuery.Condition);
            if (queryOrders != null && usualQuery.DefaultOrders != null && usualQuery.DefaultOrders.Count > 0)
            {
                queryOrders.Default = usualQuery.DefaultOrders;
            }
        }

        queryConditions.Conditions.SetDisplayName(UniqueId, GetString<UsualQuery>());
    }
}
