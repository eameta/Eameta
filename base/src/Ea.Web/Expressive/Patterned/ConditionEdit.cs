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
using System.Text;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.UI;
using Ea.Web.Iconic;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ConditionEdit : AbstractConditionEdit
    {
        private readonly HtmlInputString displayInput;
        private readonly HtmlClientButton button;

        /// <summary>
        /// 
        /// </summary>
        public ConditionEdit()
        {
            HtmlDiv group = new HtmlDiv().AddCss(InputGroupCssName.InputGroup).AppendTo<HtmlDiv>(Controls);

            group.Controls.Add(displayInput = new HtmlInputString());
            displayInput.IsShowClientId = true;

            group.Controls.Add(button = new HtmlClientButton());
            button.AddCss(BtnCssName.Btn, BtnCssName.BtnFormControl);
            button.Controls.Add(new HtmlIcon() { IconKey = new EnumIconKey(Bicons.Pencil) });
            button.IsShowClientId = true;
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
        protected internal override void PreRender()
        {
            if (InitialValue != null)
            {
                try
                {
                    displayInput.InitialValue = InitialValue.GetDisplayPlain(RunningContext, EditExpressionResource);
                }
                catch(Exception ex)
                {
                    displayInput.InitialValue = EaException.Brief(ex);
                    InitialValue = null;
                }
            }

            base.PreRender();

            ConditionEditOptions options = DataContext.Get<ConditionEditOptions>();
            button.AddAttribute(HtmlAttribute.Onclick, string.Concat(options.HandlerName, ".edit()"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonDictionary BuildOptions()
        {
            JsonDictionary options = base.BuildOptions();
            options.Add("onval", new JsonValue(new StringBuilder("function(value,displayText){")
                                                              .Append("$('#").Append(displayInput.ClientId).Append("').val(displayText);")
                                                              .Append("}").ToString(), true));
            return options;
        }
    }
}
