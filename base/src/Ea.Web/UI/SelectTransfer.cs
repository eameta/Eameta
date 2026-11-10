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

using Ea.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 用Select构建的穿梭控件，可从左选择到右，且右边还可以上下排序
    /// </summary>
    public sealed class SelectTransfer<T>: SelectTransfer
    {
        readonly HtmlSelect<T> candidatingSelect;
        readonly HtmlSelect<T> selectedSelect;
        readonly HtmlInputString selectedInput;

        /// <summary>
        /// 
        /// </summary>
        public SelectTransfer()
        {
            new HtmlDiv()
                .AddCss("candidating")
                .Append(candidatingSelect = new HtmlSelect<T>()
                {
                    Multiple = true,
                    IsShowClientId = true,
                    EnhancePluginEnable = false
                })
                .AppendTo(Controls);
            candidatingSelect.AddCss(SizingCssName.W100);

            // 中间按钮区
            HtmlDiv selectButtons = new HtmlDiv().AddCss("select-btns").AppendTo<HtmlDiv>(Controls);
            /*
            new HtmlClientButton().SetHtmlContent("<span>>></span>").AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, BtnCssName.BtnSmall, "btn-select-all")
                .AppendTo<HtmlClientButton>(selectButtons.Controls);*/
            new HtmlClientButton().SetHtmlContent("<span>></span>").AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, BtnCssName.BtnSmall, "btn-select")
                .AppendTo<HtmlClientButton>(selectButtons.Controls);
            new HtmlClientButton().SetHtmlContent("<span><</span>").AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, BtnCssName.BtnSmall, "btn-unselect")
                .AppendTo<HtmlClientButton>(selectButtons.Controls);
            /*
            new HtmlClientButton().SetHtmlContent("<span><<</span>").AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, BtnCssName.BtnSmall, "btn-unselect-all")
                .AppendTo<HtmlClientButton>(selectButtons.Controls);*/

            new HtmlDiv()
                .AddCss("selected")
                .Append(selectedSelect = new HtmlSelect<T>()
                {
                    Multiple = true,
                    SortEnable = false,
                    IsShowClientId = true,
                    EnhancePluginEnable = false
                })
                .AppendTo(Controls);
            selectedSelect.AddCss(SizingCssName.W100);

            // 排序按钮区
            HtmlDiv sortButtons = new HtmlDiv().AddCss("sort-btns").AppendTo<HtmlDiv>(Controls);
            new HtmlClientButton().SetContent("↑").AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, BtnCssName.BtnSmall, "btn-up")
                .AppendTo<HtmlClientButton>(sortButtons.Controls);
            new HtmlClientButton().SetContent("↓").AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, BtnCssName.BtnSmall , "btn-down")
                .AppendTo<HtmlClientButton>(sortButtons.Controls);

            selectedInput = new HtmlInputString(HtmlInputType.Hidden).AppendTo<HtmlInputString>(Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlSelect<T> CandidatingSelect
        {
            get => candidatingSelect;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlSelect<T> SelectedSelect
        {
            get => selectedSelect;
        }

        /// <summary>
        /// 
        /// </summary>
        public ControlDataItemCollection<T> CandidatingOptions
        {
            get => candidatingSelect.Options;
        }

        /// <summary>
        /// 
        /// </summary>
        public ControlDataItemCollection<T> SelectedOptions
        {
            get => selectedSelect.Options;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            Script.RegisterAfterJs(new JavascriptBuilder("new Ea.UI.SelectTransfer(").String(ClientId).Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out T[] values)
        {
            string jsonString;
            if (selectedInput.TryGetPostBackValue(out jsonString))
            {
                JsonArray jsonArray = JsonNode.Parse(jsonString).AsArray();
                List<T> list = new List<T>(jsonArray.Count);
                foreach(JsonValue jsonValue in jsonArray)
                {
                    list.Add(Kernel.Plain.Deserialize<T>((string)jsonValue.Value));
                }
                values = list.ToArray();
                return true;
            }

            values = null;
            return false;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class SelectTransfer: AbstractHtmlElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public SelectTransfer() : base(HtmlTag.Div)
        {
        }
    }
}
