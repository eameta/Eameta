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
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyStringArrayTagifyInput<TData>: AbstractPropertyInput<TData, string[]>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyStringArrayTagifyInput(string propertyName) : base(propertyName, HtmlInputType.None)
        {
            AddCss(FormCssName.FormControl);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            JsonDictionary options = new JsonDictionary();

            IsShowClientId = true;
            Script.RegisterAfterJs(new JavascriptBuilder($"new Tagify(").JQuery(this).Append(".get(0),").Append(options).Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valueString"></param>
        /// <returns></returns>
        protected override string[] DeserializeValue(string valueString)
        {
            if (string.IsNullOrEmpty(valueString))
            {
                return Array.Empty<string>();
            }

            JsonArray jsonArray = JsonObject.Deserialize(valueString).As<JsonArray>();
            List<string> result = new List<string>(jsonArray.Count);
            foreach (JsonDictionary jd in jsonArray)
            {
                result.Add(jd.GetValue<string>("value"));
            }
            return result.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string SerializeValue(string[] value)
        {
            if (value == null)
            {
                return "[]";
            }

            string jsonString = Plain.Serialize(value);
            try
            {
                // Json形式（从tagify返回）
                JsonArray jsonArray = JsonObject.Deserialize(jsonString).As<JsonArray>();
                List<string> result = new List<string>(jsonArray.Count);
                foreach (JsonDictionary jd in jsonArray)
                {
                    result.Add(jd.GetValue<string>("value"));
                }
                return Plain.Serialize(result.ToArray());
            }
            catch
            {
                // 简单文本数组形式
                return jsonString;
            }
        }
    }
}
