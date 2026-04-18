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
[GuidAttribute("7fed9303-a906-4ed8-b021-2e550dfebfe5")] //0393ed7f06a9d84eb0212e550dfebfe5
[DataControlDescription(DataControlTargets.Edit, typeof(MultiSiciteBfield), IsDefault = true)]
public sealed class MultiSiciteBfieldInput: AbstractBfieldHtmlElementControl<MultiSiciteBfield>, IFormControl
{
    readonly HtmlDiv view;
    readonly NamedInputHidden valueInput;
    readonly HtmlClientButton button;

    /// <summary>
    /// 
    /// </summary>
    public MultiSiciteBfieldInput(): base(HtmlTag.Div)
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

        // 确保有基本样式
        if (CssName.IsEmpty())
        {
            AddCss(InputGroupCssName.InputGroup, MultiPickerControlCssName.Edit);
        }

        EntitySicite entitySicite = Bfield.SiciteBfield.EntitySicite;
        AddAttribute(HtmlAttribute.DataEntity, Plain.Serialize(Bfield.Parent.Entity.Sn));
        AddAttribute(HtmlAttribute.DataBfield, BfieldName);
        Edata hostData = GetEdata(DataContext);
        AddAttribute(HtmlAttribute.DataId, hostData.Id.ToString());
        AddAttribute("data-child-field", Bfield.SiciteBfield.EntitySicite.LocalIdFieldName);

        DataIslandInquiry inquiry = new DataIslandInquiry(RunningContext);
        ICollection<Edata> childDataList = inquiry.GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
        JsonArray initialJson = new JsonArray();
        foreach (Edata childData in childDataList)
        {
            DataKey siciteDataKey = childData.GetDataKey(entitySicite);
            string token = inquiry.GetToken(RunningContext, siciteDataKey) ?? siciteDataKey.ToString();
            initialJson.Add(new JsonArray().Add(siciteDataKey.ToString()).Add(token));
        }
        valueInput.InitialValue = initialJson.ToString();

        if (MultiSiciteBfieldMultiplePickerPopup.TryGetResponder(RunningContext, Bfield, out Responder responder))
        {
            AddAttribute(HtmlAttribute.DataPopup, new UrlBuilder(responder).ToAbsoluteUrl(RunningContext, Request));
        }

        Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".MultiSiciteBfieldInput();"));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="prodromal"></param>
    protected override void CollectControl(bool prodromal)
    {
        Edata hostData = DataContext.Get<Edata>(DataName);
        EntitySicite entitySicite = Bfield.SiciteBfield.EntitySicite;
        ICollection<Edata> childDataList = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
        Dictionary<DataKey, Edata> childDataDict = CUtil.ToDict(childDataList, d => d.GetDataKey(entitySicite));

        JsonArray currentJsons;
        if (valueInput.TryGetPostBackValue(out string jsonString))
        {
            currentJsons = JsonObject.Deserialize(jsonString).As<JsonArray>();
        }
        else
        {
            currentJsons = new JsonArray();
        }

        HashSet<DataKey> siciteDataKeys = new HashSet<DataKey>();
        foreach (JsonArray currentJson in currentJsons)
        {
            DataKey siciteDataKey = Plain.DeserializeDataKey((string)currentJson[0].As<JsonValue>().Value);
            siciteDataKeys.Add(siciteDataKey);
            if (!childDataDict.ContainsKey(siciteDataKey))
            {
                // 新增
                Edata newData = Bfield.ChildBentity.CreateNew(RunningContext, Comb.NewComb());
                newData.SetDataKey(Bfield.SiciteBfield.EntityIdCite, siciteDataKey);
                newData.SetId(Comb.NewComb());
                newData[Bfield.EntityChild.ChildSicite.LocalIdFieldName] = hostData.Id;
                DataIsland.Create(newData.DataKey);
                DataIsland.Set(newData.DataKey, newData.ToKeyValuePairs());
            }
        }

        // 删除不存在
        foreach (Edata data in childDataList)
        {
            DataKey siciteDataKey = data.GetDataKey(entitySicite);
            if (!siciteDataKeys.Contains(siciteDataKey))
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
