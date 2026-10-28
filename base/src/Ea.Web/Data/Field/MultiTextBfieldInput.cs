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
using Ea.Json;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Child))]
    [Childfree]
    [GuidAttribute("11cb9b03-46c1-4cab-b965-8f43c4549a09")] //039bcb11c146ab4cb9658f43c4549a09
    [DataControlDescription(DataControlTargets.Edit, typeof(MultiTextBfield), IsDefault = true)]
    public sealed class MultiTextBfieldInput: AbstractBfieldTextArea<MultiTextBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EntityField textField = Bfield.TextBfield.EntityField;
            Edata hostData = GetEdata(DataContext);

            DataIslandInquiry inquiry = new DataIslandInquiry(RunningContext);
            ICollection<Edata> childDataList = inquiry.GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
            JsonArray jsonArray = new JsonArray();
            foreach (Edata childData in childDataList)
            {
                string text = childData.GetString(textField.Name);
                jsonArray.Add(new JsonObject().AddValue("value", text));
            }
            InitialValue = jsonArray.ToJsonString();

            JsonObject options = new JsonObject();
            options.AddValue("maxTags", 10)
                .Add("whitelist", GetWhitelist())
                .Add("dropdown", new JsonObject()
                                        .AddValue("maxItems", 20)
                                        .AddValue("classname", "tags-look")
                                        .AddValue("enabled", 0));

            IsShowClientId = true;
            Script.RegisterAfterJs(new JavascriptBuilder($"new Tagify(").JQuery(this).Append(".get(0),").Append(options).Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();
            Rows = 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private JsonArray GetWhitelist()
        {
            List<string> texts = RunningContext.Actuator<IDao>().CreateCriteria(Bfield.ChildBentity.EntityName)
                .Distinct()
                .AddOrder(Order.Asc(Bfield.TextBfield.EntityField.ToExpression()))
                .SetMaxResults(999)
                .ExecuteScalars<string>(Bfield.TextBfield.EntityField.ToExpression(), false);
            JsonArray jsonArray = new JsonArray();
            texts.ForEach(text => jsonArray.Add(text));
            return jsonArray;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata hostData = DataContext.Get<Edata>(DataName);
            EntityField textField = Bfield.TextBfield.EntityField;
            ICollection<Edata> childDataList = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
            Dictionary<string, Edata> childDataDict = CUtil.ToDict(childDataList, d => d.GetString(textField.Name));

            JsonArray currentJsons;
            if (TryGetPostBackValue(out string jsonString) && !string.IsNullOrWhiteSpace(jsonString))
            {
                currentJsons = JsonNode.Parse(jsonString).AsArray();
            }
            else
            {
                currentJsons = new JsonArray();
            }

            HashSet<string> texts = new HashSet<string>();
            foreach (JsonObject currentJson in currentJsons)
            {
                string text = currentJson.GetValue<string>("value");
                texts.Add(text);
                if (!childDataDict.ContainsKey(text))
                {
                    // 新增
                    Edata newData = Bfield.ChildBentity.CreateNew(RunningContext, Comb.NewComb());
                    newData.SetId(Comb.NewComb());
                    newData[Bfield.EntityChild.ChildSicite.LocalIdFieldName] = hostData.Id;
                    newData[textField.Name] = text;
                    DataIsland.Create(newData.DataKey);
                    DataIsland.Set(newData.DataKey, newData.ToKeyValuePairs());
                }
            }

            // 删除不存在
            foreach (Edata data in childDataList)
            {
                string text = data.GetString(textField.Name);
                if (!texts.Contains(text))
                {
                    // 删除
                    DataIsland.Delete(data.DataKey);
                }
            }
        }
    }
}
