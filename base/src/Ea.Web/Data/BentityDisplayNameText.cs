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

using System.Runtime.InteropServices;
using Ea.Globalization;
using Ea.Net;
using Ea.Xml;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Entity)]
    [XmlSerializable]
    [Guid("98d79603-98fe-445a-a1cf-140426cf4848")] //0396d798fe985a44a1cf140426cf4848
    public sealed class BentityDisplayNameText : AbstractHtmlElementControl, IEntityControl
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityDisplayNameText() : base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        public BentityDisplayNameText(string entityName) : this()
        {
            EntityName = entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 替代文本
        /// </summary>
        public AbstractText AlternativeText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetPureText()
        {
            if (AlternativeText != null)
            {
                string text = AlternativeText.Get(RunningContext);
                if (!string.IsNullOrEmpty(text))
                {
                    return text;
                }
            }
            return GetBentity(EntityName).DisplayName.Get(RunningContext) ?? EntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetText()
        {
            return GetPureText();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(GetText(), writer);
        }
    }
}
