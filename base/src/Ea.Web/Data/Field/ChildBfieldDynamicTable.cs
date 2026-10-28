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
using Ea.Expressive;
using Ea.Json;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 子表动态表格
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Table)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Child))]
    [Children(typeof (DynamicTableColumn), true)]
    [GuidAttribute("d7d57403-22b1-4489-9fa4-76e350ca85c3")] //0374d5d7b12289449fa476e350ca85c3
    [DataControlDescription(DataControlTargets.Edit, typeof(ChildBfield), IsDefault = true)]
    public sealed class ChildBfieldDynamicTable : DynamicTable, IBfieldControl, IDataControl
    {
        private AbstractChildBfield bfieldCache;
        private Bentity tableBentityCache;

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private AbstractChildBfield Bfield
        {
            get { return bfieldCache ??= GetBentity(EntityName).Get(BfieldName).As<AbstractChildBfield>(); }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override Bentity EditingBentity
        {
            get { return tableBentityCache ??= Bfield.ChildBentity; }
        }

        /// <summary>
        /// 数据名
        /// </summary>
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override BentityRuntimeAccess GetBentityRuntimeAccess()
        {
            BentityRuntimeAccess bentityRuntimeAccess = DataContext.Get<BentityRuntimeAccess>(DataName);
            return bentityRuntimeAccess.GetJoin(Bfield.EntityChild.NegativeJoinSequence.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override IEnumerable<Edata> GetDataList()
        {
            Edata primary = DataContext.Get<Edata>(DataName);
            ICollection<Edata> c = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, primary.DataKey, Bfield.EntityChild.NegativeJoinSequence);
            // 筛选已删除
            List<Edata> list = new List<Edata>(c);
            list.RemoveAll(data => data.Status == DataStatus.Deleting);

            list.Sort(new EdataSorte(RunningContext, Bfield.ChildBentity.Entity, Bfield.GetOrders(RunningContext)).Compare);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonObject GetCreateInitials()
        {
            Edata primary = DataContext.Get<Edata>(DataName);
            return new JsonObject().AddValue(Bfield.EntityChild.ChildSicite.LocalIdField.Name, primary.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dynamicGridOptions"></param>
        protected override void BuildDynamicTableOptions(JsonObject dynamicGridOptions)
        {
            base.BuildDynamicTableOptions(dynamicGridOptions);

            EntityField ordinalField = Bfield.EntityChild.OrdinalField;
            if (ordinalField != null)
            {
                dynamicGridOptions.Add("ordinal", new JsonObject()
                    .AddValue("field", ordinalField.Name)
                    .AddValue("type", ordinalField.DataType.NetType.Name));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            List<Edata> postBackDataList = GetPostBackDataList();
            foreach (Edata postBackData in postBackDataList)
            {
                DataIsland.Set(postBackData.DataKey, postBackData.ToKeyValuePairs());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            Initialize(runningContext);

            if (!runningContext.Service<IBentityAppearanceService>().TryGet(Bfield.ChildBentity.EntityName, out BentityAppearance bentityAppearance))
            {
                return;
            }

            AbstractChildBfield childBfield = Bfield;
            bentityAppearance.DefaultTable.LoadDynamicTableColumns(runningContext, true, this, listColumn =>
                listColumn is BentityAppearanceTableBfieldColumn bfieldColumn
                    && ChildBfieldColumnFilter.IsIgnored(runningContext, childBfield, bfieldColumn.Bfield));
        }
    }
}