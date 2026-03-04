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
    [GuidAttribute("7fed9303-a906-4ed8-b021-2e550dfebfe5")] //0393ed7f06a9d84eb0212e550dfebfe5
    [DataControlDescription(DataControlTargets.Edit, typeof(MultiSiciteBfield), IsDefault = true)]
    public sealed class MultiSiciteBfieldInput: AbstractBfieldControl<MultiSiciteBfield>, IFormControl
    {
        readonly HtmlDiv inputGroup;
        readonly HtmlDiv view;
        readonly NamedInputHidden valueInput;
        readonly HtmlClientButton button;

        /// <summary>
        /// 
        /// </summary>
        public MultiSiciteBfieldInput()
        {
            inputGroup = new HtmlDiv()
                .AddCss(InputGroupCssName.InputGroup, MultiPickerControlCssName.Edit)
                .AppendTo<HtmlDiv>(Controls);
            inputGroup.IsShowClientId = true;

            view = new HtmlDiv()
                .AddCss(FormCssName.FormControl)
                .AppendTo<HtmlDiv>(inputGroup.Controls);

            inputGroup.Controls.Add(valueInput = new NamedInputHidden());

            button = new HtmlClientButton()
                .AddCss(BtnCssName.Btn, BtnCssName.BtnFormControl)
                .AppendTo<HtmlClientButton>(inputGroup.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EntitySicite entitySicite = Bfield.SiciteBfield.EntitySicite;
            inputGroup.AddAttribute(HtmlAttribute.DataEntity, Plain.Serialize(Bfield.Parent.Entity.Sn));
            inputGroup.AddAttribute(HtmlAttribute.DataBfield, BfieldName);
            Edata hostData = GetEdata(DataContext);
            inputGroup.AddAttribute(HtmlAttribute.DataId, hostData.Id.ToString());
            inputGroup.AddAttribute("data-child-field", Bfield.SiciteBfield.EntitySicite.LocalIdFieldName);

            DataIslandInquiry inquiry = new DataIslandInquiry(RunningContext);
            ICollection<Edata> childDataList = inquiry.GetJoinings(RunningContext, hostData.DataKey, Bfield.EntityChild.NegativeJoinSequence);
            JsonArray jsonArray = new JsonArray();
            foreach (Edata childData in childDataList)
            {
                DataKey siciteDataKey = childData.GetDataKey(entitySicite);
                string token = inquiry.GetToken(RunningContext, siciteDataKey) ?? siciteDataKey.ToString();
                jsonArray.Add(childData.ToKeyValueJson(Kernel).Add("$", token));
            }
            valueInput.InitialValue = jsonArray.ToString();

            if (MultiSiciteBfieldMultiplePickerPopup.TryGetResponder(RunningContext, Bfield, out Responder responder))
            {
                inputGroup.AddAttribute(HtmlAttribute.DataPopup, new UrlBuilder(responder).ToAbsoluteUrl(RunningContext, Request));
            }

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(inputGroup).Append(".MultiSiciteBfieldInput();"));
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

            HashSet<DataKey> biciteDataKeys = new HashSet<DataKey>();
            foreach (JsonDictionary currentJson in currentJsons)
            {
                DataKey biciteDataKey = new DataKey(entitySicite.TargetEntity.Sn, Plain.DeserializeComb(currentJson.GetValue<string>(entitySicite.LocalIdFieldName)));
                biciteDataKeys.Add(biciteDataKey);
                if (!childDataDict.ContainsKey(biciteDataKey))
                {
                    // 新增
                    Edata newData = Bfield.ChildBentity.CreateNew(RunningContext, Comb.NewComb());
                    newData.LoadJson(Kernel, currentJson, true);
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
                if (!biciteDataKeys.Contains(siciteDataKey))
                {
                    // 删除
                    DataIsland.Delete(data.DataKey);
                }
            }
        }
    }
}
