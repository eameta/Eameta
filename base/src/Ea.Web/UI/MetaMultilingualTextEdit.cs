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
using System.Threading;
using System.Xml.Serialization;
using Ea.Data;
using Ea.Globalization;
using Ea.Meta;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaMultilingualTextEdit<TData> : AbstractHtmlElementControl, INamingContainer
    {
        private List<HtmlInputString> inputs;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public MetaMultilingualTextEdit(string propertyName): base(HtmlTag.Div)
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PlaceHolder
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId { get => true; set => base.IsShowClientId = value; }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            TData target = DataContext.Get<TData>(DataName);
            MetaMultilingualText metaMultilingualText = Eval.Do<MetaMultilingualText>(Kernel, target, PropertyName);
            try
            {
                int index = 0;
                foreach (CultureInfo cultureInfo in Service<IGlobalService>().Model.Cultures)
                {
                    HtmlInputString input = inputs[index];
                    input.InitialValue = metaMultilingualText.DesigningGetMeta(RunningContext, cultureInfo);

                    if (!string.IsNullOrEmpty(PlaceHolder))
                    {
                        input.PlaceHolder = PlaceHolder;
                    }
                    else
                    {
                        string candidate = metaMultilingualText.DesigningGetCandidate(RunningContext, cultureInfo);
                        if (!String.IsNullOrEmpty(candidate))
                        {
                            input.PlaceHolder = candidate;
                        }
                    }

                    index++;
                }
            }
            catch (MetaPathException)
            {
                // 忽略路径格式错误导致的异常
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            inputs = new List<HtmlInputString>();
            foreach (CultureInfo cultureInfo in Service<IGlobalService>().Model.Cultures)
            {
                HtmlDiv inputGroup = new HtmlDiv().AddCss(InputGroupCssName.InputGroup, SpacingCssName.MB1).AppendTo<HtmlDiv>(Controls);
                new HtmlSpan().SetContent(cultureInfo.NativeName).AddCss(InputGroupCssName.InputGroupText).AppendTo(inputGroup.Controls);
                inputs.Add(new HtmlInputString().AppendTo<HtmlInputString>(inputGroup.Controls));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData target = DataContext.Get<TData>(DataName);
            MetaMultilingualText metaMultilingualText = Eval.Do<MetaMultilingualText>(Kernel, target, PropertyName);
            int index = 0;
            foreach (CultureInfo cultureInfo in Service<IGlobalService>().Model.Cultures)
            {
                HtmlInputString input = inputs[index];
                if (!input.TryGetPostBackValue(out string value) || string.IsNullOrEmpty(value))
                {
                    continue;
                }

                metaMultilingualText.Designings.Set(new CultureText(cultureInfo, value));
                index++;
            }
        }
    }
}