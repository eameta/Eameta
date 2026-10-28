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
    [HtmlTag(HtmlTag.Ul)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Child))]
    [GuidAttribute("059b8903-8f06-4abe-b31c-72de37bac299")] //03899b05068fbe4ab31c72de37bac299
    [DataControlDescription(DataControlTargets.Edit, typeof(MultiIntCiteBfield), IsDefault = true)]
    public sealed class MultiIntCiteBfieldSelect: AbstractBfieldSelect<Int32, MultiIntCiteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool Multiple { get => true; set => base.Multiple = value; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runtimeAccess"></param>
        protected override void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
        {
            base.PreRenderWhenReadWrite(runtimeAccess);
            BindSelect();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void Ready()
        {
            base.Ready();
            SortEnable = false;
        }

        /// <summary>
        /// 
        /// </summary>
        private void BindSelect()
        {
            Bentity intCiteBentity = GetBentity(Bfield.IntCiteBfield.EntityIntCite.TargetEntityName);
            Edata citor = GetEdata(DataContext);
            List<Edata> dataList = Bfield.IntCiteBfield.GetAll(RunningContext, citor);
            if (intCiteBentity.GroupBfield == null)
            {
                foreach (Edata data in dataList)
                {
                    AddOption(data.GetToken(Kernel), data.IntId);
                }
            }
            else
            {
                foreach (Edata data in dataList)
                {
                    string group = intCiteBentity.GroupBfield.Format(RunningContext, data, null);
                    AddOption(data.GetToken(Kernel), data.IntId, group);
                }
            }

            Edata hostData = GetEdata(DataContext);

            HashSet<int> initalCheckedValues = new HashSet<int>();
            foreach (Edata childData in new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence))
            {
                initalCheckedValues.Add(childData.GetInt32(Bfield.IntCiteBfield.EntityIntCite.LocalIdFieldName));
            }
            InitialValues = initalCheckedValues.ToArray<int>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata hostData = DataContext.Get<Edata>(DataName);
            ICollection<Edata> childDataList = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
            Dictionary<int, Edata> childDataDict = CUtil.ToDict(childDataList, d => d.GetInt32(Bfield.IntCiteBfield.EntityIntCite.LocalIdFieldName));

            int[] currentIntIds;
            if (!TryGetPostBackValue(out currentIntIds))
            {
                currentIntIds = new int[0];
            }

            foreach (int intId in currentIntIds)
            {
                if (!childDataDict.ContainsKey(intId))
                {
                    // 新增
                    Edata newData = Bfield.ChildBentity.CreateNew(RunningContext, Comb.NewComb());
                    newData[Bfield.EntityChild.ChildSicite.LocalIdFieldName] = hostData.Id;
                    newData[Bfield.IntCiteBfield.EntityIntCite.LocalIdFieldName] = intId;
                    DataIsland.Create(newData.DataKey);
                    DataIsland.Set(newData.DataKey, newData.ToKeyValuePairs());
                }
            }

            // 删除不存在
            foreach (Edata data in childDataList)
            {
                if (!currentIntIds.Contains(data.GetInt32(Bfield.IntCiteBfield.EntityIntCite.LocalIdFieldName)))
                {
                    // 删除
                    DataIsland.Delete(data.DataKey);
                }
            }
        }
    }
}
