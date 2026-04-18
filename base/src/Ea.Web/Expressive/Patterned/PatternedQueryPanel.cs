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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Expressive;
using Ea.Xml;
using Ea.Web.Iconic;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Query)]
    [XmlSerializable]
    [GuidAttribute("20c17e03-08d5-4350-b07b-42850ff13ab6")] //037ec120d5085043b07b42850ff13ab6
    public sealed class PatternedQueryPanel : AbstractConditionEdit, INamingContainer
    {
        private readonly HtmlSpan labelSpan;
        private readonly HtmlInputString textInput;
        private readonly HtmlClientButton button;

        /// <summary>
        /// 
        /// </summary>
        public PatternedQueryPanel()
        {
            HtmlDiv group = new HtmlDiv().AddCss(InputGroupCssName.InputGroup).AppendTo<HtmlDiv>(Controls);

            group.Controls.Add(labelSpan = new HtmlSpan());
            labelSpan.AddCss(InputGroupCssName.InputGroupText);

            group.Controls.Add(textInput = new HtmlInputString());
            textInput.AddCss(FormCssName.FormControl);
            textInput.AddAttribute(HtmlAttribute.ReadOnly, null);
            textInput.PostBackValueEnable = false;

            group.Controls.Add(button = new HtmlClientButton());
            button.AddCss(BtnCssName.Btn, BtnCssName.BtnFormControl);
            button.Controls.Add(new HtmlIcon() { IconKey = new EnumIconKey(Bicons.Pencil) });
            button.IsShowClientId = true;
        }

        /// <summary>
        /// 在顶层窗口打开（默认为真）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsTop
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool LabelIsShow
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            if (EditExpressionResource == null)
            {
                EditExpressionResource = ExpressionResource;
            }

            base.PreRender();

            if (LabelIsShow)
            {
                labelSpan.SetContent(GetString(UsualText.FilterCondition));
            }
            else
            {
                labelSpan.Visible = false;
            }

            ConditionEditOptions options = DataContext.Get<ConditionEditOptions>();
            button.AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder(options.HandlerName).Append(".edit()").ToString());

            if (TryGetPostBackValue(out Expression editingCondition) && !Expression.IsNullOrEmpty(editingCondition))
            {
                textInput.InitialValue = editingCondition.GetDisplayPlain(RunningContext, EditExpressionResource);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            if (LabelIsShow)
            {
                labelSpan.SetContent(GetString(UsualText.FilterCondition));
            }
            else
            {
                labelSpan.Visible = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonDictionary BuildOptions()
        {
            JsonDictionary options = base.BuildOptions();
            options.Add("isTop", IsTop)
                .Add("onval", new JsonValue(new StringBuilder("function(value,displayText){")
                                                              .Append("Ea.pb('").Append(button.ClientId).Append("');")
                                                              .Append("}").ToString(), true));
            return options;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            QueryConditions queryConditions = DataContext.Get<QueryConditions>();

            // 正在编辑的条件
            Expression editingCondition;
            if (TryGetPostBackValue(out editingCondition))
            {
                if (editingCondition != null && !editingCondition.IsEmpty)
                {
                    queryConditions.Conditions.Add(UniqueId, editingCondition);
                }
            }

            queryConditions.Conditions.SetDisplayName(UniqueId, "搜索条件");
        }
    }
}
