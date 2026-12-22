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
using Ea.Data;
using Ea.Net;
using Ea.Web.UI.Designable;
using Ea.Xml;
using Markdig;
using Markdig.Syntax;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractTextBfield), FilterType = typeof(ControlFilter))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("d0449903-e040-46eb-ab28-8d2fee43925f")] //039944d040e0eb46ab288d2fee43925f
    public sealed class TextBfieldMarkdownView : AbstractBfieldControl<AbstractTextBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            Edata data = DataContext.Get<Edata>(DataName);
            string value = data.GetString(Bfield.EntityFieldName);
            bool hasCode = HasFencedCode(value);

            if (hasCode)
            {
                writer.RenderLinkStyleSheet(new SimpleUrlBuilder("/prism/prism.css").ToAbsoluteUrl(RunningContext, Request.PathBase));
            }

            if (!string.IsNullOrEmpty(value))
            {
                // 查看场景不附加数据岛标识（__island 仅用于编辑时取得已上传但尚未保存的图片）
                MarkdownUtil.HtmlRender(RunningContext, Request, false, writer, value, withIsland: false);
            }

            if (hasCode)
            {
                writer.AddAttribute(HtmlAttribute.Type, "module");
                writer.TryAddNonce();
                writer.RenderBeginTag(HtmlTag.Script);
                writer.WriteScriptImport(null, new SimpleUrlBuilder("/prism/prism.js").ToAbsoluteUrl(RunningContext, Request.PathBase));
                writer.WriteLine("window.Prism.highlightAll();");
                writer.RenderEndTag();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode("Display ", writer);
            writer.RenderBeginTag(HtmlTag.Strong);
            HttpUtil.HtmlEncode("Markdown", writer);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 判断内容是否包含围栏代码块（``` 或 ~~~，允许行首空白）。
        /// 只有存在代码块时才需要加载 Prism 的样式与高亮脚本；
        /// 按行判断可避免把行内的 ~~（删除线）误当成围栏。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static bool HasFencedCode(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            foreach (string line in value.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string trimmed = line.TrimStart(' ', '\t');
                if (trimmed.StartsWith("```", StringComparison.Ordinal) || trimmed.StartsWith("~~~", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ControlFilter : IDataControlFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="creationOptions"></param>
            /// <returns></returns>
            public bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions)
            {
                if (creationOptions.Bfield is LongTextBfield longBfield)
                {
                    return longBfield.Formatting == Text.TextFormatting.Markdown;
                }
                else if (creationOptions.Bfield is TextBfield textBfield)
                {
                    return textBfield.Formatting == Text.TextFormatting.Markdown;
                }
                return false;
            }
        }
    }
}