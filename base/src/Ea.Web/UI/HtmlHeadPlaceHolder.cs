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
using System.IO;
using System.Reflection;
using System.Text;
using Ea.Logging;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.Css;
using Ea.Web.Script;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HtmlHeadPlaceHolder: Control
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            bool debugResource = WebConfigurationSection.GetCurrent().DebugResource;

            // 指定icon图标，避免不必要的请求（否则浏览器每次都会尝试请求根目录下的favicon.ico）
            writer.AddAttribute(HtmlAttribute.Rel, "shortcut icon");
            writer.AddAttribute(HtmlAttribute.Href, Request.PathBase + "/favicon.ico");
            writer.RenderBeginTag(HtmlTag.Link);
            writer.RenderEndTag();

            // 页面标题
            if (!String.IsNullOrEmpty(PageTitle))
            {
                writer.RenderBeginTag(HtmlTag.Title);
                HttpUtil.HtmlEncode(PageTitle, writer);
                writer.RenderEndTag();
            }

            // 页面META
            if (Page.HeadMetaItems.HasKeys())
            {
                foreach(var name in Page.HeadMetaItems.AllKeys)
                {
                    writer.AddAttribute(HtmlAttribute.Name, name);
                    writer.AddAttribute(HtmlAttribute.Content, Page.HeadMetaItems[name]);
                    writer.RenderBeginTag(HtmlTag.Meta);
                    writer.RenderEndTag();
                }
            }

            // 样式表放在最开始，这一条其实和用户访问期望有关。
            // CSS 放到最顶部，浏览器能够有针对性的对 HTML 页面从顶到下进行解析和渲染。
            // 没有人喜欢等待，而浏览器已经考虑到了这一点。
            Logger.Start("Write Css Tag", "DebugResource");
            try
            {
                writer.WriteLine();
                WriteCss(writer, debugResource);
            }
            finally
            {
                Logger.Stop();
            }

            // 脚本
            WriteJs(writer, debugResource);
        }

        #region 样式

        /// <summary>
        /// 样式
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="debugResource"></param>
        private void WriteCss(HtmlWriter writer, bool debugResource)
        {
            if (Responder.Mold.DisableCss)
            {
                return;
            }

            // 内嵌样式管理器
            CssResourceManager cssResourceManager = CssResourceManager.GetInstance(RunningContext);

            // 调试情况下，不合并样式，方便调试
            if (debugResource)
            {
                // 全局内嵌样式
                cssResourceManager.WritePublic(RunningContext, Request, writer);

                // 全局自定义样式
                GetNecessaryCss.Write(RunningContext, Request, writer);

                // 全局控件样式
                GetEnumCss.Write(RunningContext, Request, writer);

                // 全局定义型样式
                GetMetaCss.Write(RunningContext, Request, writer);
            }
            else
            {
                // 正式运行情况下，合并样式，提高效率
                GetGlobalCss.Write(RunningContext, Request, writer);
            }

            // 响应者特别对应的样式资源
            switch (Responder.Mold.PageType)
            {
                case PageType.Mdi:
                    GetMdiCss.Write(RunningContext, Request, writer);
                    break;

                case PageType.MdiController:
                    cssResourceManager.Write(RunningContext, Request, writer, "Ea.Web.Resources.MdiController.css", debugResource);
                    break;
            }
        }

        #endregion

        /// <summary>
        /// 脚本
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="debugResource"></param>
        private void WriteJs(HtmlWriter writer, bool debugResource)
        {
            if (Responder.Mold.DisableJs)
            {
                return;
            }

            // 注册所有脚本

            // 注册插件多语言脚本
            Logger.Start("Write Javascript Tag", "DebugResource");
            try
            {
                StringBuilder errorWriter = new StringBuilder();

                // 插件多语言脚本
                try
                {
                    using (new PerformanceLog(Logger, nameof(GetAddinJsLang)))
                        writer.RenderScript(GetAddinJsLang.GetUrl(RunningContext, Request, errorWriter));
                }
                catch (Exception ex)
                {
                    writer.WriteComment(EaException.MessageAndStack(ex));
                }

                writer.WriteLine();

                // 元模型多语言脚本
                try
                {
                    using (new PerformanceLog(Logger, nameof(GetMetaJsLang)))
                        writer.RenderScript(GetMetaJsLang.GetUrl(RunningContext, Request, errorWriter));
                }
                catch (Exception ex)
                {
                    writer.WriteComment(EaException.MessageAndStack(ex));
                }

                writer.WriteLine();

                // 插件常量脚本
                try
                {
                    using (new PerformanceLog(Logger, nameof(GetAddinJsConst)))
                        writer.RenderScript(GetAddinJsConst.GetUrl(RunningContext, Request, errorWriter));
                }
                catch (Exception ex)
                {
                    writer.WriteComment(EaException.MessageAndStack(ex));
                }

                writer.WriteLine();

                // 元模型常量脚本
                try
                {
                    using (new PerformanceLog(Logger, nameof(GetMetaJsConst)))
                        writer.RenderScript(GetMetaJsConst.GetUrl(RunningContext, Request, errorWriter));
                }
                catch (Exception ex)
                {
                    writer.WriteComment(EaException.MessageAndStack(ex));
                }

                writer.WriteLine();

                // 合并固定脚本
                try
                {
                    if (debugResource)
                    {
                        // 调试模型下，不合并脚本，方便从调试资源位置读取最新脚本
                        using (new PerformanceLog(Logger, nameof(ScriptResourceManager)))
                            ScriptResourceManager.GetInstance(RunningContext).Write(RunningContext, Request, writer);
                    }
                    else
                    {
                        // 呈现合并后的固定脚本，提高效率
                        using (new PerformanceLog(Logger, nameof(GetGlobal)))
                            writer.RenderScript(GetGlobal.GetUrl(RunningContext, Request));
                    }
                }
                catch (Exception ex)
                {
                    writer.WriteComment(EaException.MessageAndStack(ex));
                }

                // 打印错误
                if (errorWriter.Length > 0)
                {
                    writer.WriteComment(errorWriter.ToString());
                }
            }
            catch (Exception ex)
            {
                writer.WriteComment(EaException.MessageAndStack(ex));
            }
            finally
            {
                Logger.Stop();
            }
        }
    }
}
