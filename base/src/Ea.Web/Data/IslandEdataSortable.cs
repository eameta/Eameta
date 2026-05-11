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

using Ea.Data.Island;
using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Data
{
    /// <summary>
    /// 数据岛式数据调序控件
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Island))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("287f8903-bbe7-47e6-8551-a3d871dc45ce")] //03897f28e7bbe6478551a3d871dc45ce
    public sealed class IslandEdataSortable: AbstractHtmlContainerElementControl, IEntityControl, IPostBackEventHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public IslandEdataSortable(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsShowClientId { get => true; set => base.IsShowClientId = value; }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 采用回发方式（如果调序的项有回发，如执行按钮，则调序应采用回发方式）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool UsePostBack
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

            JavascriptBuilder builder = new JavascriptBuilder().JQuery(this)
                .Append(".sortable(").Append(CreateSortableOptions()).Append(")")
                .Append(".disableSelection();");
            Script.RegisterAfterJs(builder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private JsonDictionary CreateSortableOptions()
        {
            Entity entity = GetEntity(EntityName);
            if (UsePostBack)
            {
                // 回发方式
                return new JsonDictionary()
    .Add("update", new JsonValue(@$"function(){{
var ids = [];
$('#{ClientId}').children().each(function(){{if($(this).attr('ea-data-id')) ids.push($(this).attr('ea-data-id'));}});
var postData = [{entity.Sn}];
postData.push(ids);
Ea.pb('{ClientId}','{UniqueId}',JSON.stringify(postData));
}}", true));
            }
            else
            {
                // 仅数据岛同步方式
                return new JsonDictionary()
                    .Add("update", new JsonValue(@$"function(){{
var ids = [];
$('#{ClientId}').children().each(function(){{if($(this).attr('ea-data-id')) ids.push($(this).attr('ea-data-id'));}});
Ea.Island.reorder({entity.Sn},ids);
}}", true));
            }
        }

        #region IPostBackEventHandler 接口方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        async Task IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
        {
            JsonArray jsonArray = JsonObject.Deserialize(eventArgument).As<JsonArray>();
            int entitySn = Convert.ToInt32(jsonArray[0].As<JsonValue>().Value);

            string[] idStrings = jsonArray[1].As<JsonArray>().GetValues<string>();
            List<Comb> ids = new(idStrings.Length);
            foreach (string idString in idStrings)
            {
                ids.Add(Plain.DeserializeComb(idString));
            }

            using (DataIslandBatcher batcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                batcher.Reorder(entitySn, ids);
                batcher.Commit();
            }
            RunningContext.SaveDataIsland();
        }

        #endregion
    }
}
