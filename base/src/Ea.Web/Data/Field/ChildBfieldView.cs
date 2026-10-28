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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Table)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Child))]
    [Children]
    [GuidAttribute("d8d57403-4436-4966-aac1-37ad7d672e50")] //0374d5d836446649aac137ad7d672e50
    [DataControlDescription(DataControlTargets.View, typeof(ChildBfield), IsDefault = true)]
    public sealed class ChildBfieldView : AbstractBfieldControl<AbstractChildBfield>, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public ChildBfieldView()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 从数据岛加载数据
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool FromIsland
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            Edata host = current.Get<Edata>(DataName);

            List<Edata> children;
            if (FromIsland)
            {
                children = new(new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, host.DataKey, Bfield.EntityChild.NegativeJoinSequence));
                children.RemoveAll(data => data.Status == DataStatus.Deleting);
                children.Sort(new EdataSorte(RunningContext, Bfield.ChildBentity.Entity, Bfield.GetOrders(RunningContext)).Compare);
            }
            else
            {
                children = Bfield.EntityChild.NegativeJoinSequence.Inquiry(RunningContext.Actuator<IDao>(), host, Bfield.GetOrders(RunningContext));
            }

            current.SetMulti(children);

            BentityRuntimeAccess hostBra = current.Get<BentityRuntimeAccess>(DataName);
            current.Set(hostBra.GetJoin(Bfield.EntityChild.NegativeJoinSequence.ToString()));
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
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            new Table()
                .AddCss(TableCssName.Table, TableCssName.Second)
                .SetDynamicPresence(runningContext.Kernel.GetTypeId<ChildBfieldViewTableDynamicPresence>())
                .AppendTo(Controls);
        }
    }
}
