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
using Ea.Web.Iconic;
using Ea.Web.Script;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 主题切换控件（浅色 / 深色 / 自动）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [Script(Tags = new string[] { "Ea.Web.Resources.Ea.UI.ThemeSwitch.js" })]
    [GuidAttribute("bc48bc30-68c0-49f8-ae32-05c70248de79")] //30bc48bcc068f849ae3205c70248de79
    public sealed class ThemeSwitch : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 浅色主题
        /// </summary>
        private const string THEME_LIGHT = "light";

        /// <summary>
        /// 深色主题
        /// </summary>
        private const string THEME_DARK = "dark";

        /// <summary>
        /// 自动主题
        /// </summary>
        private const string THEME_AUTO = "auto";

        /// <summary>
        /// bootstrap 图标组名称
        /// </summary>
        private const string ICON_GROUP = "bootstrap-icons";

        /// <summary>
        /// 按钮标识后缀
        /// </summary>
        private const string BUTTON_ID_SUFFIX = "_btn";

        /// <summary>
        /// 
        /// </summary>
        public ThemeSwitch()
            : base(HtmlTag.Div)
        {
            AddCss(DropdownCssName.Dropdown, "ea-theme-switch");
        }

        /// <summary>
        /// 按钮文字
        /// </summary>
        public AbstractText Text
        {
            get;
            set;
        }

        /// <summary>
        /// 是否显示按钮文字
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool ShowText
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 下拉菜单是否右对齐
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool MenuEnd
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            // 供客户端脚本识别控件实例
            AddAttribute("data-ea-theme-switch", "1");

            if (IsDesigningControl)
            {
                return;
            }

            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            DesigningContent = GetString("SwitchTheme");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (IsDesigningControl)
            {
                RenderDesigningPlaceholder(writer);
                return;
            }

            RenderButton(writer);
            RenderMenu(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            Text = new PlainText(runningContext.Kernel.Resource.GetString(typeof(ThemeSwitch), "SwitchTheme"));
        }

        /// <summary>
        /// 呈现设计时占位内容
        /// </summary>
        /// <param name="writer"></param>
        private void RenderDesigningPlaceholder(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "nav-link dropdown-toggle");
            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            writer.RenderBeginTag(HtmlTag.Button);

            RenderIcon(writer, "circle-half", true, null);
            if (ShowText)
            {
                writer.AddAttribute(HtmlAttribute.Class, "d-lg-none ms-2");
                writer.RenderBeginTag(HtmlTag.Span);
                writer.Write(GetString("SwitchTheme"));
                writer.RenderEndTag();
            }

            writer.RenderEndTag();
        }

        /// <summary>
        /// 呈现触发按钮
        /// </summary>
        /// <param name="writer"></param>
        private void RenderButton(HtmlWriter writer)
        {
            string text = GetButtonText();

            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            writer.AddAttribute(HtmlAttribute.Id, GetButtonClientId());
            writer.AddAttribute(HtmlAttribute.Class, "nav-link dropdown-toggle");
            writer.AddAttribute("data-bs-toggle", "dropdown");
            writer.AddAttribute("data-bs-display", "static");
            writer.AddAttribute("aria-expanded", "false");
            writer.AddAttribute("aria-label", text);
            writer.AddAttribute("data-ea-theme-label", text);
            writer.RenderBeginTag(HtmlTag.Button);

            RenderIcon(writer, "sun", false, THEME_LIGHT);
            RenderIcon(writer, "moon-stars", false, THEME_DARK);
            RenderIcon(writer, "circle-half", true, THEME_AUTO);

            if (ShowText)
            {
                writer.AddAttribute(HtmlAttribute.Class, "d-lg-none ms-2");
                writer.RenderBeginTag(HtmlTag.Span);
                writer.Write(text);
                writer.RenderEndTag();
            }

            writer.RenderEndTag();
        }

        /// <summary>
        /// 呈现下拉菜单
        /// </summary>
        /// <param name="writer"></param>
        private void RenderMenu(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, MenuEnd ? "dropdown-menu dropdown-menu-end" : "dropdown-menu");
            writer.AddAttribute("aria-labelledby", GetButtonClientId());
            writer.RenderBeginTag(HtmlTag.Ul);

            RenderItem(writer, THEME_LIGHT, "sun");
            RenderItem(writer, THEME_DARK, "moon-stars");
            RenderItem(writer, THEME_AUTO, "circle-half");

            writer.RenderEndTag();
        }

        /// <summary>
        /// 呈现一个主题选项
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="theme"></param>
        /// <param name="iconName"></param>
        private void RenderItem(HtmlWriter writer, string theme, string iconName)
        {
            bool active = theme == THEME_AUTO;

            writer.RenderBeginTag(HtmlTag.Li);

            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            writer.AddAttribute(HtmlAttribute.Class,
                active
                    ? "dropdown-item d-flex align-items-center active"
                    : "dropdown-item d-flex align-items-center");
            writer.AddAttribute("data-bs-theme-value", theme);
            writer.AddAttribute("aria-pressed", active ? "true" : "false");
            writer.RenderBeginTag(HtmlTag.Button);

            writer.AddAttribute(HtmlAttribute.Class, "icon me-2 opacity-50");
            writer.RenderBeginTag(HtmlTag.I);
            RenderIconContent(writer, iconName);
            writer.RenderEndTag();

            writer.Write(GetThemeText(theme));

            // </button>
            writer.RenderEndTag();
            // </li>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 呈现按钮上的主题图标
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="iconName"></param>
        /// <param name="visible"></param>
        /// <param name="iconTheme"></param>
        private void RenderIcon(HtmlWriter writer, string iconName, bool visible, string iconTheme)
        {
            writer.AddAttribute(HtmlAttribute.Class, "icon");
            if (!string.IsNullOrEmpty(iconTheme))
            {
                writer.AddAttribute("data-ea-theme-icon", iconTheme);
            }
            if (!visible)
            {
                writer.AddAttribute("style", "display:none");
            }
            writer.RenderBeginTag(HtmlTag.I);
            RenderIconContent(writer, iconName);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 呈现图标内容
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="iconName"></param>
        private void RenderIconContent(HtmlWriter writer, string iconName)
        {
            Icon icon;
            if (Service<IIconService>().TryGet(new SymbolIconKey(iconName, ICON_GROUP), out icon))
            {
                writer.Write(icon.GetHtml());
            }
        }

        /// <summary>
        /// 获取按钮文字
        /// </summary>
        /// <returns></returns>
        private string GetButtonText()
        {
            string text = Text == null ? null : Text.Get(RunningContext);
            return string.IsNullOrEmpty(text) ? GetString("SwitchTheme") : text;
        }

        /// <summary>
        /// 获取主题选项文字
        /// </summary>
        /// <param name="theme"></param>
        /// <returns></returns>
        private string GetThemeText(string theme)
        {
            switch (theme)
            {
                case THEME_LIGHT:
                    return GetString("Light");

                case THEME_DARK:
                    return GetString("Dark");

                default:
                    return GetString("Auto");
            }
        }

        /// <summary>
        /// 获取按钮的客户端标识
        /// </summary>
        /// <returns></returns>
        private string GetButtonClientId()
        {
            return ClientId + BUTTON_ID_SUFFIX;
        }
    }
}
