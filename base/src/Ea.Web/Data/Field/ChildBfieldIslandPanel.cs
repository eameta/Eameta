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
using System.Globalization;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Island;
using Ea.Json;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 子表编辑面板
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Child))]
    [Children]
    [GuidAttribute("1ffb8803-12c1-4054-803e-400885ab4edc")] //0388fb1fc1125440803e400885ab4edc
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractChildBfield), IsDefault = false)]
    public sealed class ChildBfieldIslandPanel: AbstractBfieldControl<AbstractChildBfield>
    {
        const string JS = @"(function(island, datas, tokens){
$.each(datas, function (i, data) {
    island.edataPool.set(new Ea.Data.Edata(data));
});

$.each(tokens, function (dataKey, token) {
    island.dataTokenPool.set(dataKey, token);
});

})";

        /// <summary>
        /// 
        /// </summary>
        public ChildBfieldIslandPanel()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 注册到客户端数据岛
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IsRegisterClientIsland
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 包含空Id数据
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IncludeEmptyIdData
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Edata primary = GetEdata(parent);
            List<Edata> children = new List<Edata>(new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, primary.DataKey, Bfield.EntityChild.NegativeJoinSequence, IncludeEmptyIdData))
                .FindAll(data => data.Status != DataStatus.Deleting);
            children.Sort(new EdataSorte(RunningContext, Bfield.ChildBentity.Entity, Bfield.GetOrders(RunningContext)).Compare);

            if (IncludeEmptyIdData)
            {
                Edata empty = children.Find(data => data.Id.IsEmpty);
                if (empty != null)
                {
                    children.Remove(empty);
                }
                else
                {
                    empty = Bfield.ChildBentity.CreateNew(RunningContext, Comb.Empty);
                    empty.SetDataKey(Bfield.ChildBentity.ParentBfield.EntitySicite, primary.DataKey);

                    using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
                    {
                        dataIslandBatcher.Create(empty.DataKey, empty.ToKeyValuePairs());
                        dataIslandBatcher.Commit();
                    }
                    RunningContext.SaveDataIsland();
                }
                children.Add(empty);
            }

            current.SetMulti(children);

            BentityRuntimeAccess hostBra = current.Get<BentityRuntimeAccess>(DataName);
            current.Set(hostBra.GetJoin(Bfield.EntityChild.NegativeJoinSequence.ToString()));

            if (IsRegisterClientIsland)
            {
                EdataTable dt = new EdataTable(Bfield.ChildBentity.Entity);
                dt.AddRange(children);
                current.Set(dt);
            }

            if (IncludeEmptyIdData)
            {
                // 空模版，用于数据岛新增数据后，清空Id空数据
                Edata emptyTemplate = Bfield.ChildBentity.CreateNew(RunningContext, Comb.Empty);
                emptyTemplate.SetDataKey(Bfield.ChildBentity.ParentBfield.EntitySicite, primary.DataKey);
                current.Set<PlainDictionary>(nameof(Comb.Empty), emptyTemplate.ToKeyValuePairs());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<Edata>(Bfield.ChildBentity.ToSpecs())
                .Add<BentityRuntimeAccess>();
            if (IsRegisterClientIsland)
            {
                current.Add<EdataTable>();
            }
            if (IncludeEmptyIdData)
            {
                current.Add<PlainDictionary>(nameof(Comb.Empty), Bfield.ChildBentity.ToSpecs());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            JsonArray dataJsonList = new JsonArray();
            JsonObject tokenJsons = new JsonObject();
            foreach (Edata data in DataContext.Get<EdataTable>())
            {
                dataJsonList.Add(data.ToJson(Kernel));
                foreach (DataToken dataToken in new DataIslandInquiry(RunningContext).GetTokens(RunningContext, data))
                {
                    tokenJsons.Set(dataToken.DataKey.ToString(), JsonValue.Create(dataToken.Token));
                }
            }

            Script.RegisterBeforeJs(new JavascriptBuilder(JS).Append("(")
                .Append("Ea.Island")
                .Comma().Append(dataJsonList)
                .Comma().Append(tokenJsons)
                .Append(");"));
        }
    }
}