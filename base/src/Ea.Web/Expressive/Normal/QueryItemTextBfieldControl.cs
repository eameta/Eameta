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
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d1b98203-a857-4821-8f5b-9daf6ef983ec")] //0382b9d157a821488f5b9daf6ef983ec
    [Product(typeof(AbstractTextBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemTextBfieldControl: QueryItemBfieldControl
    {
        readonly HtmlSelect<LikeMatchMode> modeSelect;
        readonly HtmlInputString input;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemTextBfieldControl()
        {
            HtmlDiv inputGroup = new HtmlDiv();
            Body.Add(inputGroup);
            inputGroup.AddCss(InputGroupCssName.InputGroup);
            inputGroup.Controls.Add(modeSelect = new HtmlSelect<LikeMatchMode>());
            modeSelect.EnhancePluginEnable = false;
            modeSelect.SortEnable = false;
            modeSelect.FocusDisable = true;
            inputGroup.Controls.Add(input = new HtmlInputString());
        }

        /// <summary>
        /// 固定匹配模式
        /// </summary>
        public LikeMatchMode? FixedMode
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (FixedMode.HasValue)
            {
                modeSelect.SetVisible(false);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            if (FixedMode.HasValue)
            {
                modeSelect.SetVisible(false);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            modeSelect.AddOption(GetString(LikeMatchMode.Start), LikeMatchMode.Start);
            modeSelect.AddOption(GetString(LikeMatchMode.End), LikeMatchMode.End);
            modeSelect.AddOption(GetString(LikeMatchMode.Any), LikeMatchMode.Any);
            modeSelect.AddOption(GetString(LikeMatchMode.Advance), LikeMatchMode.Advance);
            modeSelect.AddStyle("max-width", "fit-content");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            string text;
            if (input.TryGetPostBackValue(out text))
            {
                if (string.IsNullOrEmpty(text))
                {
                    return null;
                }

                LikeMatchMode mode;
                if (FixedMode.HasValue)
                {
                    mode = FixedMode.Value;
                }
                else
                {
                    mode = modeSelect.GetPostBackValue(LikeMatchMode.Start);
                }

                return new LikeExpression(QueryItemBfield.Variables[0], mode, text);
            }
            return null;
        }
    }
}
