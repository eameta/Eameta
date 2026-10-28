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

namespace Ea.Web.Data.Field;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[HtmlTag(HtmlTag.Ul)]
[ControlTag(ControlTag.Field, nameof(BfieldControlTag.Child))]
[GuidAttribute("4af5a103-16fa-4545-a65c-460505e5d679")] //03a1f54afa164545a65c460505e5d679
[DataControlDescription(DataControlTargets.Edit, typeof(MultiMetaEnumBfield), IsDefault = true)]
public sealed class MultiMetaEnumBfieldCheckBoxList: AbstractBfieldControl<MultiMetaEnumBfield>, INamingContainer, IFormControl
{
    /// <summary>
    /// 
    /// </summary>
    public MultiMetaEnumBfieldCheckBoxList()
        : base(DataResourceCreatingType.Inherit)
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

        Edata hostData = current.Get<Edata>(DataName);

        HashSet<string> initalCheckedValues = new HashSet<string>();
        foreach(Edata childData in new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence))
        {
            initalCheckedValues.Add(Plain.Serialize(childData.GetInt32(Bfield.MetaEnumBfield.EntityFieldName)));
        }

        current.Set(new CheckBoxListOptions(UniqueId, initalCheckedValues));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.Add<CheckBoxListOptions>();
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        foreach(var item in Bfield.MetaEnumBfield.GetItems(RunningContext))
        {
            CreateItem(item);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    private void CreateItem(MetaEnumItem item)
    {
        HtmlInputCheckBox checkBox = new HtmlInputCheckBox();
        checkBox.Value = Plain.Serialize(item.Id);
        checkBox.WrapLabel(item.DisplayName.Get(RunningContext), true).AppendTo(Controls);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void RenderChildren(HtmlWriter writer)
    {
        base.RenderChildren(writer);

        // 加个隐藏文本，用于区别不显示和全部不选中
        writer.RenderInputHidden(JoinUniqueId(UniqueId, "a"), String.Empty);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="prodromal"></param>
    protected override void CollectControl(bool prodromal)
    {
        if (!Form.Contains(JoinUniqueId(UniqueId, "a")))
        {
            // 控件没有呈现，不收集数据
            return;
        }

        Edata hostData = DataContext.Get<Edata>(DataName);
        ICollection<Edata> childDataList = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
        Dictionary<int, Edata> childDataDict = CUtil.ToDict(childDataList, d => d.GetInt32(Bfield.MetaEnumBfield.EntityFieldName));

        CheckBoxListOptions checkBoxListOptions = DataContext.Get<CheckBoxListOptions>();

        HashSet<int> currentKeys = new HashSet<int>(Form.GetArray<int>(checkBoxListOptions.Name));
        foreach(int key in currentKeys)
        {
            if (!childDataDict.ContainsKey(key))
            {
                // 新增
                Edata newData = Bfield.ChildBentity.CreateNew(RunningContext, Comb.NewComb());
                newData[Bfield.EntityChild.ChildSicite.LocalIdFieldName] = hostData.Id;
                newData[Bfield.MetaEnumBfield.EntityFieldName] = key;
                DataIsland.Create(newData.DataKey);
                DataIsland.Set(newData.DataKey, newData.ToKeyValuePairs());
            }
        }

        // 删除不存在
        foreach(Edata data in childDataList)
        {
            if (!currentKeys.Contains(data.GetInt32(Bfield.MetaEnumBfield.EntityFieldName)))
            {
                // 删除
                DataIsland.Delete(data.DataKey);
            }
        }
    }
}
