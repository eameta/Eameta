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

using Ea.Globalization;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 展开收起按钮
    /// </summary>
    [XmlSerializable]
    [Children]
    [GuidAttribute("26969703-3738-41ce-b545-52044fe5a8b2")] //039796263837ce41b54552044fe5a8b2
    [HtmlTag(HtmlTag.Button)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Button))]
    public class HtmlClientMoreButton: AbstractHtmlButton
    {
        const string JS = @"(function(btn){
  let container = btn.closest('.query-simple'), text = btn.text(), moreText = btn.attr('ea-more-text'), inputHidden = $('#' + container.attr('ea-input-hidden'));
  function toggle(more){
    if(more){
      container.addClass('more');
      btn.text(moreText);
    }else{
      container.removeClass('more');
      btn.text(text);
    }
    let value = more?'1':'0';
    inputHidden.val(value);
    Ea.Pages.form(inputHidden.attr('name'), value);
  }
  btn.click(function(){
    toggle(!container.hasClass('more'));
  });
  toggle(container.hasClass('more'));
})";

        /// <summary>
        /// 展开时的文字
        /// </summary>
        public AbstractText MoreText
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
            if (MoreText != null)
            {
                string moreText = MoreText.Get(RunningContext);
                if (!string.IsNullOrEmpty(moreText))
                {
                    AddAttribute("ea-more-text", moreText);
                }
            }
            Script.RegisterAfterJs(new JavascriptBuilder(JS).LeftBracket().JQuery(this).RightBracketSemicolon());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            Content = new EnumText(UsualText.More);
            MoreText = new EnumText(UsualText.Collapse);
        }
    }
}
