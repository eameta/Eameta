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
using System.IO;
using System.Reflection;
using System.Text;
using Ea.Logging;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.Css;
using Ea.Web.Resource;
using Ea.Web.Responsive;
using Ea.Web.Script;
using Ea.Web.Static;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HtmlHeadPlaceHolder: Control
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 标准页样式资源
        /// </summary>
        private const string MDI_CONTROLLER_CSS = "Ea.Web.Resources.MdiController.css";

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
                writer.WriteLine();

                // 全局控件样式
                GetEnumCss.Write(RunningContext, Request, writer);
                writer.WriteLine();

                // 全局定义型样式
                GetMetaCss.Write(RunningContext, Request, writer);
                writer.WriteLine();

                // 标准页样式
                GetMdiCss.Write(RunningContext, Request, writer);
                writer.WriteLine();
            }
            else
            {
                // 正式运行情况下，合并样式，提高效率
                // 合并结果写入 wwwroot 下的静态文件（首次运行时写入，文件名含内容 Hash），之后页面直接引用静态文件；
                // 调试模式、开关关闭或写盘失败时回退到动态请求。
                GlobalCss globalCss = RunningContext.Service<ICssService>().GlobalCss;
                string url = StaticResourcePublisher.TryPublish(RunningContext, Request, nameof(GetGlobalCss), "css", globalCss.Hash,
                                                                () => globalCss.GetContent(RunningContext, Request));
                if (url == null)
                {
                    GetGlobalCss.Write(RunningContext, Request, writer);
                }
                else
                {
                    writer.RenderLinkStyleSheet(url);
                }
                writer.WriteLine();
            }

            // 响应者特别对应的样式资源
            switch (Responder.Mold.PageType)
            {
                case PageType.MdiController:
                    {
                        // 调试模式下直接从资源读取，才能改完即生效
                        if (debugResource || !WriteMdiControllerCss(writer, cssResourceManager))
                        {
                            cssResourceManager.Write(RunningContext, Request, writer, MDI_CONTROLLER_CSS, debugResource);
                        }
                        writer.WriteLine();
                    }
                    break;
            }
        }

        /// <summary>
        /// 写出标准页样式：非调试模式下优先引用 wwwroot 下的静态文件，返回是否已写出
        /// <para>
        /// 该资源本由 GetWebResource 动态提供，这里保持内容与之完全一致（原样字节，不做样式地址处理）。
        /// </para>
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="cssResourceManager"></param>
        /// <returns></returns>
        private bool WriteMdiControllerCss(HtmlWriter writer, CssResourceManager cssResourceManager)
        {
            WebResource webResource = WebResourceManager.GetInstance(RunningContext.Kernel).Get(cssResourceManager.InternalGet(MDI_CONTROLLER_CSS).ResourceKey);
            string url = StaticResourcePublisher.TryPublish(RunningContext, Request, nameof(GetMdiCss), "css", webResource.InternalGetHash(RunningContext),
                                                            () => webResource.InternalReadBytes(RunningContext));
            if (url == null)
            {
                return false;
            }

            writer.RenderLinkStyleSheet(url);
            return true;
        }

        #endregion

        #region 脚本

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
                    {
                        JavascriptLang lang = RunningContext.Service<IJavascriptAddinLangService>().GetLang(CultureInfo.CurrentUICulture);
                        AppendError(errorWriter, lang.Error);
                        RenderStaticScript(writer, BuildLangName(nameof(GetAddinJsLang), lang.Culture), lang.Hash, () => lang.Content,
                                           () => GetAddinJsLang.GetUrl(RunningContext, Request, new StringBuilder()));
                    }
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
                    {
                        JavascriptLang lang = RunningContext.Service<IJavascriptMetaLangService>().GetLang(CultureInfo.CurrentUICulture);
                        AppendError(errorWriter, lang.Error);
                        RenderStaticScript(writer, BuildLangName(nameof(GetMetaJsLang), lang.Culture), lang.Hash, () => lang.Content,
                                           () => GetMetaJsLang.GetUrl(RunningContext, Request, new StringBuilder()));
                    }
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
                    {
                        IJavascriptAddinConstantService service = RunningContext.Service<IJavascriptAddinConstantService>();
                        AppendError(errorWriter, service.Error);
                        RenderStaticScript(writer, nameof(GetAddinJsConst), service.Hash, () => service.GetContent(RunningContext, Request),
                                           () => GetAddinJsConst.GetUrl(RunningContext, Request, new StringBuilder()));
                    }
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
                    {
                        IJavascriptMetaConstantService service = RunningContext.Service<IJavascriptMetaConstantService>();
                        AppendError(errorWriter, service.Error);
                        RenderStaticScript(writer, nameof(GetMetaJsConst), service.Hash, () => service.GetContent(RunningContext, Request),
                                           () => GetMetaJsConst.GetUrl(RunningContext, Request, new StringBuilder()));
                    }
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
                        // 同样优先引用 wwwroot 下的静态文件
                        using (new PerformanceLog(Logger, nameof(GetGlobal)))
                        {
                            GlobalScript globalScript = RunningContext.Service<IScriptService>().GlobalScript;
                            RenderStaticScript(writer, nameof(GetGlobal), globalScript.Hash, () => globalScript.GetContent(RunningContext, Request),
                                               () => GetGlobal.GetUrl(RunningContext, Request));
                        }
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

        /// <summary>
        /// 写出脚本标签：非调试模式下优先引用 wwwroot 下的静态文件（首次运行时写入，文件名含内容 Hash），
        /// 调试模式、开关关闭或写盘失败时回退到动态请求地址。
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="name">静态资源逻辑名</param>
        /// <param name="hash">内容 Hash</param>
        /// <param name="contentFactory">内容生成方法</param>
        /// <param name="fallbackUrlFactory">回退用的动态请求地址生成方法</param>
        private void RenderStaticScript(HtmlWriter writer, string name, string hash, Func<string> contentFactory, Func<string> fallbackUrlFactory)
        {
            string url = StaticResourcePublisher.TryPublish(RunningContext, Request, name, "js", hash, contentFactory);
            writer.RenderScript(url ?? fallbackUrlFactory());
        }

        /// <summary>
        /// 收集脚本生成过程中的错误（最后统一以注释输出到页面）
        /// </summary>
        /// <param name="errorBuilder"></param>
        /// <param name="error"></param>
        private static void AppendError(StringBuilder errorBuilder, string error)
        {
            if (!string.IsNullOrEmpty(error))
            {
                errorBuilder.AppendLine(error);
            }
        }

        /// <summary>
        /// 多语言脚本的静态资源逻辑名（把语言名并入文件名，便于区分不同语言的文件）
        /// </summary>
        /// <param name="baseName"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private static string BuildLangName(string baseName, CultureInfo culture)
        {
            return culture == null || string.IsNullOrEmpty(culture.Name) ? baseName : string.Concat(baseName, ".", culture.Name);
        }

        #endregion
    }
}
