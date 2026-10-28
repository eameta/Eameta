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
using Ea.Xml;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// IEdataChoice数据收集器
    /// </summary>
    [Obsolete]
    [XmlSerializable]
    [ControlTag(ControlTag.Other)]
    [GuidAttribute("01a68a03-22f5-409e-a2cc-a4a919081e6a")] //038aa601f5229e40a2cca4a919081e6a
    public sealed class EdataChoiceCollector: HtmlInputCheckBox
    {
        private string resultsClientId;
        private string resultName;

        /// <summary>
        /// 是否显示全选
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IsShowSelectAll
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public string CheckBoxName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId { get => true; set => base.IsShowClientId = value; }

        /// <summary>
        /// 
        /// </summary>
        private string ResultsClientId
        {
            get => resultsClientId ??= JoinClientId(ClientId, "rc");
        }

        /// <summary>
        /// 
        /// </summary>
        private string ResultName
        {
            get => resultName ??= JoinUniqueId(UniqueId, "r");
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            JsonArray results = new JsonArray();
            foreach (string dataIdString in Form.GetArray<string>(ResultName))
            {
                results.Add(dataIdString);
            }

            JsonObject options = new JsonObject()
                .AddValue("selectAllCheckBox", ClientId)
                .AddValue("resultsContainer", ResultsClientId)
                .AddValue("checkBoxName", CheckBoxName)
                .AddValue("resultName", ResultName)
                .Add("results", results);

            Script.RegisterAfterJs(new JavascriptBuilder("new Ea.Data.EdataChoiceCollector(").Append(options).Append(");"));

            if (!IsShowSelectAll)
            {
                AddStyle(HtmlStyle.Display, HtmlStyleValue.HIDDEN);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);

            // 呈现隐藏内容区
            writer.AddStyleAttribute(HtmlStyle.Display, HtmlStyleValue.HIDDEN);
            writer.AddAttribute(HtmlAttribute.Id, ResultsClientId);
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Entity entity = DataResource.Items.Get<IEdataChoice>(string.Empty).GetSpec<Entity>();

            List<Comb> ids = new();
            foreach (string idString in Form.GetArray<string>(ResultName))
            {
                ids.Add(Plain.DeserializeComb(idString));
            }

            IEdataChoice dataBatchChoice = new EdataChoiceDirect(entity.Name, ids);
            DataContext.Set(dataBatchChoice);
        }
    }
}
