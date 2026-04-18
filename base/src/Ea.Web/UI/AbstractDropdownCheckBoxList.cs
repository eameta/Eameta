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
using System.Collections;
using System.Collections.Generic;
using Ea.Data;
using Ea.Json;

namespace Ea.Web.UI
{
    /// <summary>
    /// 在下拉层中显示选项列表的控件
    /// </summary>
    public abstract class AbstractDropdownCheckBoxList<T>: Control
    {
        private readonly HtmlInputString valueInput;
        private readonly HtmlInputString displayInput;
        private readonly HtmlClientButton button;
        private readonly HtmlDiv dropdownMenu;
        private Func<DataContext, IEnumerable<ControlDataItem<T>>> dataItemsGetter;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractDropdownCheckBoxList(): base(DataResourceCreatingType.Inherit)
        {
            HtmlDiv group = new HtmlDiv().AddCss(InputGroupCssName.InputGroup).AppendTo<HtmlDiv>(Controls);

            group.Controls.Add(displayInput = new HtmlInputString());
            displayInput.IsShowClientId = true;

            group.Controls.Add(valueInput = new HtmlInputString(HtmlInputType.Hidden));
            valueInput.IsShowClientId = true;

            group.Controls.Add(button = new HtmlClientButton());
            button.AddCss(BtnCssName.Btn, BtnCssName.BtnFormControl, DropdownCssName.DropdownToggle);
            button.IsShowClientId = true;

            group.Controls.Add(dropdownMenu = new HtmlDiv());
            dropdownMenu.IsShowClientId = true;
            dropdownMenu.AddCss(DropdownCssName.DropdownMenu, DropdownCssName.DropdownMenuEnd, SpacingCssName.PX2);
        }

        /// <summary>
        /// 选项改变时回发
        /// </summary>
        public bool PostBackOnChanged
        {
            get;
            set;
        }

        /// <summary>
        /// 启用选择顺序
        /// </summary>
        public bool EnableSelectedOrder
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public T[] InitialCheckedValues
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public AbstractDropdownCheckBoxList<T> SetSize(int size)
        {
            displayInput.Style.Add(HtmlStyle.Width, String.Format("{0}rem", size));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public Func<DataContext, IEnumerable<ControlDataItem<T>>> DataItemsGetter
        {
            get { return dataItemsGetter; }
            set { dataItemsGetter = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlInputString DisplayInput
        {
            get { return displayInput; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            SetCheckBoxListOptions(current, InitialCheckedValues);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <param name="initialValues"></param>
        protected void SetCheckBoxListOptions(DataContext dataContext, IEnumerable initialValues)
        {
            HashSet<string> hashSet = new HashSet<string>();
            if (initialValues != null)
            {
                foreach (T value in initialValues)
                {
                    hashSet.Add(Kernel.Plain.Serialize(value));
                }
            }
            dataContext.Set(new CheckBoxListOptions(UniqueId, hashSet));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        protected virtual IEnumerable<ControlDataItem<T>> GetDataItems(DataContext dataContext)
        {
            if (DataItemsGetter != null)
            {
                return DataItemsGetter(dataContext);
            }
            throw new NotImplementedException();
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

            JsonArray dataItems = new JsonArray();
            Dictionary<string, string> displayMap = new Dictionary<string, string>();
            foreach(ControlDataItem<T> dataItem in GetDataItems(DataContext))
            {
                string valueString = Kernel.Plain.Serialize(dataItem.Value);
                string text = dataItem.Text ?? valueString;
                dataItems.Add(new JsonArray().Add(text).Add(valueString));
                displayMap.Add(valueString, text);
            }

            CheckBoxListOptions checkBoxListOptions = DataContext.Get<CheckBoxListOptions>();
            JsonArray initials = new JsonArray();
            List<string> displayItems = new List<string>();
            foreach(string initial in checkBoxListOptions.InitialCheckedValues)
            {
                string text;
                if (displayMap.TryGetValue(initial, out text))
                {
                    initials.Add(initial);
                    displayItems.Add(text ?? initial);
                }
            }

            displayInput.InitialValue = CUtil.Join(displayItems, Formatter.COMMA_SPACE);
            displayInput.AddAttribute(HtmlAttribute.ReadOnly, HtmlAttributeValue.ON);
            valueInput.InitialValue = initials.ToString();
            button.AddAttribute("data-bs-toggle", "dropdown");
            button.AddAttribute("data-reference", "parent");
            dropdownMenu.AddAttribute("aria-labelledby", displayInput.ClientId);

            JsonDictionary clientOptions = new JsonDictionary()
                .Add("valueInput", valueInput.ClientId)
                .Add("displayInput", displayInput.ClientId)
                .Add("trigger", button.ClientId)
                .Add("dropdownMenu", dropdownMenu.ClientId)
                .Add("checkBoxName", checkBoxListOptions.Name)
                .Add("dataItems", dataItems)
                .Add("enableSelectedOrder", EnableSelectedOrder)
                .Add("postBackOnChanged", PostBackOnChanged);

            JavascriptBuilder js = new JavascriptBuilder().Append("new Ea.UI.DropdownCheckBoxList(").Append(clientOptions).Append(");");
            Script.RegisterAfterJs(js);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T[] GetPostBackValue()
        {
            JsonArray valueJson = JsonObject.Deserialize(valueInput.GetPostBackValue()).As<JsonArray>();

            T[] values = new T[valueJson.Count];
            for (int i = 0; i < valueJson.Count; i++)
            {
                values[i] = Kernel.Plain.Deserialize<T>((string) valueJson[i].As<JsonValue>().Value);
            }
            return values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out T[] values)
        {
            string postBackValue;
            if (valueInput.TryGetPostBackValue(out postBackValue))
            {
                JsonArray valueJson = JsonObject.Deserialize(postBackValue).As<JsonArray>();

                values = new T[valueJson.Count];
                for (int i = 0; i < valueJson.Count; i++)
                {
                    values[i] = Kernel.Plain.Deserialize<T>((string)valueJson[i].As<JsonValue>().Value);
                }
                return true;
            }

            values = null;
            return false;
        }
    }
}
