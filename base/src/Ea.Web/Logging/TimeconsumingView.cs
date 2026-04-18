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
using Ea.Json;
using Ea.Net;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class TimeconsumingView : Control
    {
        /// <summary>
        /// 
        /// </summary>
        public TimeconsumingView()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="fieldName"></param>
        public TimeconsumingView(string tableName, string fieldName): this(tableName, fieldName, String.Empty)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="fieldName"></param>
        /// <param name="dataName"></param>
        public TimeconsumingView(string tableName, string fieldName, string dataName)
        {
            TableName = tableName;
            FieldName = fieldName;
            DataName = dataName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string TableName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string FieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 显示层级，小于等于时显示
        /// </summary>
        public int ShowLevel
        {
            get;
            set;
        } = 2;

        /// <summary>
        /// 
        /// </summary>
        public decimal Indent
        {
            get;
            set;
        } = 1.2m;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".tableTree(")
                .Append(new JsonDictionary())
                .Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Id, ClientId);
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "table table-bordered table-hover table-sm table-tree");
            writer.AddStyleAttribute("table-layout", "fixed");
            writer.RenderBeginTag(HtmlTag.Table);

            // 表头
            writer.RenderBeginTag(HtmlTag.Thead);
            writer.RenderBeginTag(HtmlTag.Tr);

            // 行号
            writer.AddStyleAttribute(HtmlStyle.Width, "3rem");
            writer.RenderBeginTag(HtmlTag.Td);
            // </td>
            writer.RenderEndTag();

            // 备注
            writer.AddAttribute(HtmlAttribute.Class, "text-nowrap");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("备注");
            // </td>
            writer.RenderEndTag();

            // 耗时
            writer.AddAttribute(HtmlAttribute.Class, "text-nowrap text-end");
            writer.AddStyleAttribute(HtmlStyle.Width, "10rem");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("耗时");
            // </td>
            writer.RenderEndTag();

            // 时刻
            writer.AddAttribute(HtmlAttribute.Class, "text-nowrap text-center");
            writer.AddStyleAttribute(HtmlStyle.Width, "6rem");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("时刻");
            // </td>
            writer.RenderEndTag();

            // 备注
            writer.AddStyleAttribute(HtmlStyle.Width, "3rem");
            writer.AddAttribute(HtmlAttribute.Class, "text-nowrap text-center");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("备注");
            // </td>
            writer.RenderEndTag();

            // </tr>
            writer.RenderEndTag();
            writer.WriteLine();
            // </thead>
            writer.RenderEndTag();


            writer.RenderBeginTag(HtmlTag.Tbody);

            SimpleTableRow row = DataContext.Get<SimpleTableRow>(DataName);
            string jsonString = row.Get<string>(FieldName);
            JsonArray json = JsonObject.Deserialize(jsonString, 256).As<JsonArray>();

            foreach(JsonDictionary child in json)
            {
                Render(writer, child, null);
            }

            // </tbody>
            writer.RenderEndTag();

            // </table>
            writer.RenderEndTag();


            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="json"></param>
        /// <param name="parentJson"></param>
        private void Render(HtmlWriter writer, JsonDictionary json, JsonDictionary parentJson)
        {
            JsonArray data = json.Get<JsonArray>("data");
            int level = Convert.ToInt32(data[5].As<JsonValue>().Value);
            JsonArray children;
            json.TryGet("nodes", out children);

            writer.AddAttribute("tid", CUtil.Join(json.Get<JsonArray>("id").GetValues<long>(),"."));
            if (parentJson != null)
            {
                writer.AddAttribute("pid", CUtil.Join(parentJson.Get<JsonArray>("id").GetValues<long>(), "."));
            }
            List<string> trCssNames = new();
            if (children == null || children.Count == 0)
            {
                trCssNames.Add("leaf");
            }
            else
            {
                trCssNames.Add("branch");
                // 指示本节点的开启和关闭情况
                trCssNames.Add(level < ShowLevel ? "opened" : "closed");
            }
            trCssNames.Add(level <= ShowLevel ? "show" : "collapse");
            writer.AddAttribute(HtmlAttribute.Class, CUtil.Join(trCssNames, Formatter.SPACE));
            writer.RenderBeginTag(HtmlTag.Tr);

            // 行号
            writer.AddAttribute(HtmlAttribute.Class, "text-end text-success");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write(data[0].As<JsonValue>().Value);
            // </td>
            writer.RenderEndTag();

            // 备注
            writer.AddAttribute(HtmlAttribute.Class, "text-nowrap text-truncate");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.AddStyleAttribute(HtmlStyle.Width, (level + 1) * Indent + "rem");
            writer.AddAttribute(HtmlAttribute.Class, "indent");
            writer.RenderBeginTag(HtmlTag.Span);
            // 有子级时显示切换图标
            if (children != null && children.Count > 0)
            {
                writer.AddAttribute(HtmlAttribute.Class, "toggler");
                writer.RenderBeginTag(HtmlTag.A);
                // </a>
                writer.RenderEndTag();
            }
            // </span>
            writer.RenderEndTag();
            HttpUtil.HtmlEncode((string)data[4].As<JsonValue>().Value, writer);
            // </td>
            writer.RenderEndTag();

            // 耗时
            writer.AddAttribute(HtmlAttribute.Class, "text-end");
            writer.RenderBeginTag(HtmlTag.Td);
            HttpUtil.HtmlEncode((string)data[3].As<JsonValue>().Value, writer);
            // </td>
            writer.RenderEndTag();

            // 时刻
            writer.AddAttribute(HtmlAttribute.Class, "text-center");
            writer.RenderBeginTag(HtmlTag.Td);
            HttpUtil.HtmlEncode((string)data[1].As<JsonValue>().Value, writer);
            // </td>
            writer.RenderEndTag();

            // 备注
            writer.AddAttribute(HtmlAttribute.Class, "text-center");
            writer.RenderBeginTag(HtmlTag.Td);
            string text = json.GetValue<string>("text");
            if (!string.IsNullOrEmpty(text))
            {
                writer.AddAttribute(HtmlAttribute.Href,
                    JsUtil.BuildHrefJs(new JavascriptBuilder("Ea.alert(").String(text).Append(")").ToString()));
                writer.RenderBeginTag(HtmlTag.A);
                HttpUtil.HtmlEncode(GetString(UsualText.View), writer);
                // </a>
                writer.RenderEndTag();
            }
            // </td>
            writer.RenderEndTag();

            // </tr>
            writer.RenderEndTag();
            writer.WriteLine();

            if (children != null)
            {
                foreach (JsonDictionary child in children)
                {
                    Render(writer, child, json);
                }
            }
        }
    }
}
