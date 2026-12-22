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

using Ea.Api;
using Ea.Authorization;
using Ea.Individual;
using Ea.Json;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[QueryString(PARAM_PATH, typeof(MetaModelKey), true)]
[GuidAttribute("e4778e03-b5cf-4867-92dc-cc79a5f426a6")] //038e77e4cfb5674892dccc79a5f426a6
sealed class TableIndividualityColWidthsSet : AbstractApiHandler<ApiStringReturn, string>
{
    private const string PARAM_PATH = "mmk";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="table"></param>
    /// <returns></returns>
    public static UrlBuilder GetUrlBuilder(IRunningContext runningContext, Table table)
    {
        return UrlBuilder.Create<TableIndividualityColWidthsSet>(runningContext.Kernel)
            .Add(PARAM_PATH, MetaUtil.BuildKey(table));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override string Process()
    {
        Principal principal = Principal.Current;
        if (principal.Identity.UserKey.IsEmpty || !principal.Identity.IsAuthenticated)
        {
            // 用户标识为空时跳过，因为标识必填
            // 或未登录时跳过，这种情况是诊断进入，考虑减少数据干扰
            return string.Empty;
        }

        MetaModelKey metaModelKey = QueryString.Get<MetaModelKey>(PARAM_PATH);
        TableIndividuality tableIndividuality = TableIndividuality.GetOrCreate(RunningContext, metaModelKey);
        if (tableIndividuality == null)
        {
            // 布局调整后表可能已被移除，忽略列宽设置
            return string.Empty;
        }
        JsonObject postJson = ReadPostJsonInput<JsonObject>();
        foreach(string designIdString in postJson.Keys)
        {
            Comb designId = Plain.DeserializeComb(designIdString);
            int width = postJson.GetValue<int>(designIdString);
            tableIndividuality.Columns.SetWidth(designId, width);
        }

        // 确保至少有一个可见列使用自动宽度，避免所有列宽之和小于表格宽度时出现自动拉伸现象
        tableIndividuality.Columns.EnsureAutoWidth();

        tableIndividuality.Save(RunningContext);

        return string.Empty;
    }
}
