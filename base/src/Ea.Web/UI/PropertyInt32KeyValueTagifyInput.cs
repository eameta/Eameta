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

using Ea.Json;
using Ea.Web.Script;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TData"></typeparam>
[Script(AfterImports = new string[] { "{Int32KeyValueTagifyInput}", "Ea.Web.Resources.Ea.UI.Int32KeyValueTagifyInput.js" })]
public sealed class PropertyInt32KeyValueTagifyInput<TData>: AbstractPropertyInput<TData, Int32KeyValue[]>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="propertyName"></param>
    public PropertyInt32KeyValueTagifyInput(string propertyName) : base(propertyName, HtmlInputType.None)
    {
        AddCss(FormCssName.FormControl);
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        IsShowClientId = true;
        JsonObject options = new JsonObject().AddValue("input", ClientId);
        Script.RegisterAfterJs(new JavascriptBuilder("Int32KeyValueTagifyInput(").Append(options).Append(");"), isModule: true);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="valueString"></param>
    /// <returns></returns>
    protected override Int32KeyValue[] DeserializeValue(string valueString)
    {
        if (string.IsNullOrEmpty(valueString))
        {
            return Array.Empty<Int32KeyValue>();
        }

        JsonArray jsonArray = JsonNode.Parse(valueString).AsArray();
        List<Int32KeyValue> result = new List<Int32KeyValue>(jsonArray.Count);
        foreach (JsonObject jd in jsonArray)
        {
            result.Add(Kernel.Plain.Deserialize<Int32KeyValue>(jd.GetValue<string>("value")));
        }
        return result.ToArray();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    protected override string SerializeValue(Int32KeyValue[] value)
    {
        if (value == null || value.Length == 0)
        {
            return "[]";
        }

        return Kernel.Plain.Serialize(value);
    }
}
