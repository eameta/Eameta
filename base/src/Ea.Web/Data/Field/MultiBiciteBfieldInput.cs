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
using Ea.Web.Mold.Data;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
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
[HtmlTag(HtmlTag.Div)]
[ControlTag(ControlTag.Field, nameof(BfieldControlTag.Child))]
[Childfree]
[GuidAttribute("6ced9303-1c8e-40ae-98fa-7a77ccf5064c")] //0393ed6c8e1cae4098fa7a77ccf5064c
[DataControlDescription(DataControlTargets.Edit, typeof(MultiBiciteBfield), IsDefault = true)]
public sealed class MultiBiciteBfieldInput: AbstractBfieldHtmlElementControl<MultiBiciteBfield>, IFormControl
{
    readonly HtmlDiv view;
    readonly NamedInputHidden valueInput;
    readonly HtmlClientButton button;

    /// <summary>
    /// 
    /// </summary>
    public MultiBiciteBfieldInput(): base(HtmlTag.Div)
    {
        view = new HtmlDiv()
            .AddCss(FormCssName.FormControl)
            .AppendTo<HtmlDiv>(Controls);

        Controls.Add(valueInput = new NamedInputHidden());

        button = new HtmlClientButton()
            .AddCss(BtnCssName.Btn, BtnCssName.BtnFormControl)
            .AppendTo<HtmlClientButton>(Controls);
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override bool IsShowClientId { get => true; set { } }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        EntityBicite entityBicite = Bfield.BiciteBfield.EntityBicite;

        // 确保有基本样式
        if (CssName.IsEmpty())
        {
            AddCss(InputGroupCssName.InputGroup, MultiPickerControlCssName.Edit);
        }

        AddAttribute(HtmlAttribute.DataEntity, Plain.Serialize(Bfield.Parent.Entity.Sn));
        AddAttribute(HtmlAttribute.DataBfield, BfieldName);
        Edata hostData = GetEdata(DataContext);
        AddAttribute(HtmlAttribute.DataId, hostData.Id.ToString());
        AddAttribute("data-child-field", Bfield.BiciteBfield.EntityBicite.LocalIdFieldName);
        AddAttribute("data-child-field2", Bfield.BiciteBfield.EntityBicite.LocalTargetFieldName);

        DataIslandInquiry inquiry = new DataIslandInquiry(RunningContext);
        ICollection<Edata> childDataList = inquiry.GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
        JsonArray initialJson = new JsonArray();
        foreach (Edata childData in childDataList)
        {
            DataKey biciteDataKey = childData.GetDataKey(entityBicite);
            string token = inquiry.GetToken(RunningContext, biciteDataKey) ?? biciteDataKey.ToString();
            initialJson.Add(new JsonArray().Add(biciteDataKey.ToString()).Add(token));
        }
        valueInput.InitialValue = initialJson.ToJsonString();

        if (!MultiBiciteBfieldPickerPopup.TryGetResponder(RunningContext, Bfield, out Responder responder))
        {
            // 字段专用页面不存在时回退到通用多表多选页
            responder = Responder.Get<BiciteMultiplePickerPopup>(RunningContext);
        }
        AddAttribute(HtmlAttribute.DataPopup, new UrlBuilder(responder).ToAbsoluteUrl(RunningContext, Request));

        Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".MultiBiciteBfieldInput();"));
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void PreRenderOnDesigning()
    {
        base.PreRenderOnDesigning();
        button.SetIcon(Iconic.Icons.EllipsisHorizontal);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="prodromal"></param>
    protected override void CollectControl(bool prodromal)
    {
        Edata hostData = DataContext.Get<Edata>(DataName);
        EntityBicite entityBicite = Bfield.BiciteBfield.EntityBicite;
        ICollection<Edata> childDataList = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
        Dictionary<DataKey, Edata> childDataDict = CUtil.ToDict(childDataList, d => d.GetDataKey(entityBicite));

        JsonArray currentJsons;
        if (valueInput.TryGetPostBackValue(out string jsonString))
        {
            currentJsons = JsonNode.Parse(jsonString).AsArray();
        }
        else
        {
            currentJsons = new JsonArray();
        }

        HashSet<DataKey> biciteDataKeys = new HashSet<DataKey>();
        foreach (JsonArray currentJson in currentJsons)
        {
            DataKey biciteDataKey = Plain.DeserializeDataKey((string)currentJson[0].AsValue().Value);
            biciteDataKeys.Add(biciteDataKey);
            if (!childDataDict.ContainsKey(biciteDataKey))
            {
                // 新增
                Edata newData = Bfield.ChildBentity.CreateNew(RunningContext, Comb.NewComb());
                newData.SetDataKey(Bfield.BiciteBfield.EntityBicite, biciteDataKey);
                newData.SetId(Comb.NewComb());
                newData[Bfield.EntityChild.ChildSicite.LocalIdFieldName] = hostData.Id;
                DataIsland.Create(newData.DataKey);
                DataIsland.Set(newData.DataKey, newData.ToKeyValuePairs());
            }
        }

        // 删除不存在
        foreach (Edata data in childDataList)
        {
            DataKey biciteDataKey = data.GetDataKey(entityBicite);
            if (!biciteDataKeys.Contains(biciteDataKey))
            {
                // 删除
                DataIsland.Delete(data.DataKey);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
    {
        base.Initialize4NewDesigningImpl(runningContext);

        AddCss(InputGroupCssName.InputGroup, MultiPickerControlCssName.Edit);
    }
}
