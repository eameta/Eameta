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
using Ea.Web.Mold.Entitic;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 子表新增面板
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Child))]
    [Children]
    [GuidAttribute("d5fb8803-cb51-4b01-b6bb-f2eb36ff4a46")] //0388fbd551cb014bb6bbf2eb36ff4a46
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractChildBfield), IsDefault = false)]
    public sealed class ChildBfieldAddPanel: AbstractBfieldControl<AbstractChildBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public ChildBfieldAddPanel()
            : base(DataResourceCreatingType.Inherit)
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
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Edata primary = GetEdata(parent);

            Edata data = Bfield.ChildBentity.CreateNew(RunningContext, Comb.Empty);
            data.SetDataKey(Bfield.ChildBentity.ParentBfield.EntitySicite, primary.DataKey);
            Edata emptyTemplate = data.Clone();

            // 对同一表的多个新增面板会重复创建数据，比如在重复式面板中，
            // 重复新增同一Id的数据会导致错误
            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                dataIslandBatcher.CreateOrModify(data.DataKey, data.ToKeyValuePairs());
                dataIslandBatcher.Commit();
            }
            RunningContext.SaveDataIsland();

            current.Set(data);

            BentityRuntimeAccess hostBra = current.Get<BentityRuntimeAccess>(DataName);
            current.Set(hostBra.GetJoin(Bfield.EntityChild.NegativeJoinSequence.ToString()));

            current.Set(nameof(Comb.Empty), emptyTemplate.ToKeyValuePairs());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Edata>(Bfield.ChildBentity.ToSpecs())
                .Add<BentityRuntimeAccess>()
                .Add<PlainDictionary>(nameof(Comb.Empty), Bfield.ChildBentity.ToSpecs());
        }
    }
}