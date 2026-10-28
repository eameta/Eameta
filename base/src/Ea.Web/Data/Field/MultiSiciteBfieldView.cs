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
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(MultiSiciteBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.File))]
    [Children]
    [XmlSerializable]
    [GuidAttribute("17f79303-e627-47d8-9ca8-37393de1d943")] //0393f71727e6d8479ca837393de1d943
    public sealed class MultiSiciteBfieldView : AbstractBfieldHtmlContainerElementControl<MultiSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public MultiSiciteBfieldView()
            : base(HtmlTag.Div, DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Edata hostData = GetEdata(parent);
            ICollection<Edata> childDataList = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
            current.SetMulti<Edata>(String.Empty, childDataList);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<Edata>(Bfield.SiciteBfield.Parent.ToSpecs());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            Kernel kernel = runningContext.Kernel;
            DynamicPresenceManager.GetInstance(kernel)
                        .GetDynamicPresence(kernel.GetTypeId<MultiSiciteBfieldViewDynamicPresence>())
                        .Load(runningContext, true, Parent, this);
        }
    }
}
