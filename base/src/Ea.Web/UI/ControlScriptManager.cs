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
using Ea.Web.Css;
using Ea.Web.Mold;
using Ea.Web.Script;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ControlScriptManager
    {
        private readonly Control control;
        private readonly List<string> beforeJavascripts = new List<string>();
        private readonly List<string> beforeModuleJavascripts = new List<string>();
        private bool beforeUseCurrentScript;

        private readonly List<string> afterJavascripts = new List<string>();
        private readonly List<string> afterModuleJavascripts = new List<string>();
        private bool afterUseCurrentScript;

        private readonly List<(string, string)> externals = new List<(string, string)>();

        private ClassNullable<ScriptAttribute> scriptAttribute;
        private ClassNullable<CssAttribute> cssAttribute;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        internal ControlScriptManager(Control control)
        {
#if DEBUG
            Debug.AssertIsNotNull(control);
#endif
            this.control = control;
        }

        /// <summary>
        /// 
        /// </summary>
        public Control Control
        {
            get { return control; }
        }

        #region 数据岛相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataItem"></param>
        public void RegisterIsland(DataItem dataItem)
        {
            if (dataItem.Type == typeof(Edata))
            {
                RegisterIsland(Control.Kernel, (Edata) dataItem.Value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="data"></param>
        private void RegisterIsland(Kernel kernel, Edata data)
        {
            if (!Control.Responder.GetExtension(Control.RunningContext).GetEnableDataIsland())
            {
                return;
            }

            string bentityHash = control.Service<IBentityService>().Configurator.Hash;
            RegisterBeforeJs(new JavascriptBuilder()
                                      .Append("Ea.Island.rv(").Append(data.ToJson(kernel).Add(bentityHash).ToJsonString()).Append(");")
                                      .ToString());
        }

        #endregion

        #region 注册资源

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        public void RegisterExternalJsResource(string resourceName)
        {
            ArgumentValidation.CheckNull(nameof(resourceName), resourceName);
            externals.Add(("res", resourceName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        public void RegisterExternalJsUrl(string url)
        {
            ArgumentValidation.CheckNull(nameof(url), url);
            externals.Add(("url", url));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        public void RegisterExternalCssUrl(string url)
        {
            ArgumentValidation.CheckNull(nameof(url), url);
            externals.Add(("css", url));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void RenderResources(HtmlWriter writer)
        {
            if (externals.Count == 0)
            {
                return;
            }

            foreach (var external in externals)
            {
                switch (external.Item1)
                {
                    case "res":
                        ScriptResourceManager.GetInstance(control.RunningContext).Write(control.RunningContext, control.Request, writer, external.Item2);
                        break;

                    case "url":
                        writer.RenderScript(external.Item2);
                        break;

                    case "css":
                        writer.RenderLinkStyleSheet(external.Item2);
                        break;
                }
            }
        }

        #endregion

        #region 注册前驱脚本

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        /// <param name="isModule"></param>
        /// <param name="useCurrentScript"></param>
        public void RegisterBeforeJs(string statement, bool isModule = false, bool useCurrentScript = false)
        {
            if (useCurrentScript && !beforeUseCurrentScript)
            {
                beforeUseCurrentScript = useCurrentScript;
            }
            if (!string.IsNullOrEmpty(statement))
            {
                if (isModule)
                {
                    beforeModuleJavascripts.Add(statement);
                }
                else
                {
                    beforeJavascripts.Add(statement);
                }
            }
        }

        /// <summary>
        /// 注册控件前脚本
        /// </summary>
        /// <param name="jsBuilder">脚本语句</param>
        /// <param name="isModule"></param>
        /// <param name="useCurrentScript"></param>
        public void RegisterBeforeJs(JavascriptBuilder jsBuilder, bool isModule = false, bool useCurrentScript = false)
        {
            ArgumentValidation.CheckNull(nameof(jsBuilder), jsBuilder);
            if (useCurrentScript && !beforeUseCurrentScript)
            {
                beforeUseCurrentScript = useCurrentScript;
            }
            if (isModule)
            {
                beforeModuleJavascripts.Add(jsBuilder.ToString());
            }
            else
            {
                beforeJavascripts.Add(jsBuilder.ToString());
            }
        }

        #region 呈现样式和前脚本

        /// <summary>
        /// 呈现样式和前脚本
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderBeforeCssJs(HtmlWriter writer)
        {
            CssAttribute cssAttr = TryGetCssAttribute();
            if (cssAttr != null)
            {
                CssResourceManager crm = CssResourceManager.GetInstance(control.RunningContext);
                crm.Write(control.RunningContext, control.Request, writer, cssAttr.ResourceName, true);
            }

            ScriptAttribute scriptAttr = null;
            bool hasTag = false, hasBeforeImport = false;
            if (ControlAnatomy.GetPool(control.Kernel).TryGet(control.GetType(), out ControlAnatomy ca))
            {
                scriptAttr = ca.Script;
                if (scriptAttr != null)
                {
                    hasTag = scriptAttr.HasTag;
                    hasBeforeImport = scriptAttr.HasBeforeImport;
                }
            }
            else
            {
                scriptAttr = TryGetScriptAttribute();
            }

            // <script src="">方式引入脚本
            if (hasTag)
            {
                ScriptResourceManager srm = ScriptResourceManager.GetInstance(control.RunningContext);
                foreach (string tag in scriptAttr.Tags)
                {
                    writer.RenderScript(srm.Get(tag).GetUrl(control.RunningContext, control.Request));
                }
            }

            // 模块脚本
            if (beforeModuleJavascripts.Count > 0)
            {
                writer.AddAttribute(HtmlAttribute.Type, "module");
                writer.TryAddNonce();
                writer.RenderBeginTag(HtmlTag.Script);

                // 导入脚本资源
                if (hasBeforeImport)
                {
                    ScriptResourceManager srm = ScriptResourceManager.GetInstance(control.RunningContext);
                    foreach (var import in scriptAttr.GetBeforeImports())
                    {
                        writer.WriteScriptImport(import.NamedImports, srm.Get(import.Src).GetUrl(control.RunningContext, control.Request));
                    }
                }

                foreach (string statement in beforeJavascripts)
                {
                    writer.WriteLine(JsMin.Minify(statement));
                }

                writer.RenderEndTag();
            }

            // 普通脚本
            if (beforeJavascripts.Count > 0)
            {
                writer.TryAddNonce();
                bool defer = string.IsNullOrEmpty(writer.TargetClientId);
                if (defer)
                {
                    writer.AddAttribute("defer", null);
                }
                writer.RenderBeginTag(HtmlTag.Script);

                if (defer)
                {
                    if (beforeUseCurrentScript)
                    {
                        writer.WriteLine("{const currentScript = document.currentScript;");
                    }
                    writer.WriteLine("document.addEventListener('DOMContentLoaded',function(){");
                }
                else
                {
                    writer.WriteLine("try{");
                    if (beforeUseCurrentScript)
                    {
                        writer.WriteLine("const currentScript = document.currentScript;");
                    }
                }

                foreach (string statement in beforeJavascripts)
                {
                    writer.WriteLine(JsMin.Minify(statement));
                }

                if (defer)
                {
                    writer.WriteLine("});");
                    if (beforeUseCurrentScript)
                    {
                        writer.WriteLine("}");
                    }
                }
                else
                {
                    writer.WriteLine("}catch(e){console.error('Inbuilt script error:',e);}");
                }

                writer.RenderEndTag();
            }
        }

        #endregion

        #endregion

        #region 注册后继脚本

        /// <summary>
        /// 注册控件后脚本
        /// </summary>
        /// <param name="statement">脚本语句</param>
        /// <param name="isModule"></param>
        /// <param name="useCurrentScript"></param>
        public void RegisterAfterJs(string statement, bool isModule = false, bool useCurrentScript = false)
        {
            if (useCurrentScript && !afterUseCurrentScript)
            {
                afterUseCurrentScript = useCurrentScript;
            }
            if (!string.IsNullOrEmpty(statement))
            {
                if (isModule)
                {
                    afterModuleJavascripts.Add(statement);
                }
                else
                {
                    afterJavascripts.Add(statement);
                }
            }
        }

        /// <summary>
        /// 注册控件后脚本
        /// </summary>
        /// <param name="jsBuilder">脚本语句</param>
        /// <param name="isModule"></param>
        /// <param name="useCurrentScript"></param>
        public void RegisterAfterJs(JavascriptBuilder jsBuilder, bool isModule = false, bool useCurrentScript = false)
        {
            ArgumentValidation.CheckNull(nameof(jsBuilder), jsBuilder);
            if (useCurrentScript && !afterUseCurrentScript)
            {
                afterUseCurrentScript = useCurrentScript;
            }
            if (isModule)
            {
                afterModuleJavascripts.Add(jsBuilder.ToString());
            }
            else
            {
                afterJavascripts.Add(jsBuilder.ToString());
            }
        }

        /// <summary>
        /// 注册对话框回调函数（供提交回调使用）
        /// </summary>
        /// <param name="funcName"></param>
        /// <param name="openerObjName"></param>
        /// <param name="openerFuncName"></param>
        /// <param name="argCount">参数数量</param>
        public void RegisterModalCallback(string funcName, string openerObjName, string openerFuncName, int argCount)
        {
            JavascriptBuilder builder = new JavascriptBuilder($"window.{funcName}=function(args){{");
            // 关闭对话框
            builder.Append("Ea.closeModal();")
                .Append("Ea.getOpener()");
            if (string.IsNullOrEmpty(openerObjName))
            {
                builder.Append("[").String(openerFuncName).Append("]");
            }
            else
            {
                builder.Append("[").String(openerObjName).Append("].").Append(openerFuncName);
            }

            // 参数
            builder.Append("(");
            for (int i = 0; i < argCount; i++)
            {
                if (i > 0)
                {
                    builder.Append(",");
                }
                builder.Append($"args[{i}]");
            }
            builder.Append(");");

            builder.Append("}");

            RegisterAfterJs(builder);
        }

        #region 呈现后置脚本

        /// <summary>
        /// 呈现后置脚本
        /// </summary>
        /// <param name="writer"></param>
        public void RenderAfterJs(HtmlWriter writer)
        {
            ScriptAttribute scriptAttr = TryGetScriptAttribute();

            if ((scriptAttr == null || !scriptAttr.HasAfterImport) && afterJavascripts.Count == 0)
            {
                // 无需呈现
                return;
            }

            // 模块脚本
            if (afterModuleJavascripts.Count > 0)
            {
                writer.AddAttribute(HtmlAttribute.Type, "module");
                writer.TryAddNonce();
                writer.RenderBeginTag(HtmlTag.Script);

                // 导入脚本资源
                if (scriptAttr != null && scriptAttr.HasAfterImport)
                {
                    ScriptResourceManager srm = ScriptResourceManager.GetInstance(control.RunningContext);
                    writer.WriteLine();
                    foreach (var (NamedImports, Src) in scriptAttr.GetAfterImports())
                    {
                        if (srm.TryGet(Src, out ScriptResource scriptResource))
                        {
                            writer.WriteScriptImport(NamedImports, scriptResource.GetUrl(control.RunningContext, control.Request));
                        }
                        else
                        {
                            writer.WriteScriptImport(NamedImports, control.Request.ResolveUrl(control.RunningContext, Src));
                        }
                    }
                }

                foreach (string statement in afterModuleJavascripts)
                {
                    writer.WriteLine(JsMin.Minify(statement));
                }

                writer.RenderEndTag();
            }

            // 普通脚本
            if (afterJavascripts.Count > 0)
            {
                bool defer = string.IsNullOrEmpty(writer.TargetClientId);
                writer.TryAddNonce();
                if (defer)
                {
                    writer.AddAttribute("defer", null);
                }
                writer.RenderBeginTag(HtmlTag.Script);

                if (defer)
                {
                    if (afterUseCurrentScript)
                    {
                        writer.WriteLine("{const currentScript = document.currentScript;");
                    }
                    writer.WriteLine("document.addEventListener('DOMContentLoaded',function(){");
                }
                else
                {
                    writer.WriteLine("try{");
                }

                foreach (string statement in afterJavascripts)
                {
                    writer.WriteLine(JsMin.Minify(statement));
                }

                if (defer)
                {
                    writer.WriteLine("});");
                    if (afterUseCurrentScript)
                    {
                        writer.WriteLine("}");
                    }
                }
                else
                {
                    writer.WriteLine("}catch(e){console.error('Inbuilt script error:',e);}");
                }

                writer.RenderEndTag();
            }
        }

        #endregion

        #endregion

        #region 内部帮助方法

        /// <summary>
        /// 获取脚本特征
        /// </summary>
        /// <returns></returns>
        private ScriptAttribute TryGetScriptAttribute()
        {
            if (scriptAttribute != null)
            {
                return scriptAttribute.Value;
            }

            ScriptAttribute sa = null;
            if (ControlAnatomy.GetPool(control.Kernel).TryGet(control.GetType(), out ControlAnatomy ca))
            {
                sa = ca.Script;
            }
            else
            {
                // 尝试用控件类型直接获取特征
                sa = Util.GetSingleAttribute<ScriptAttribute>(control.GetType(), true);
            }
            scriptAttribute = new ClassNullable<ScriptAttribute>(sa);
            return scriptAttribute.Value;
        }

        /// <summary>
        /// 获取样式特征
        /// </summary>
        /// <returns></returns>
        private CssAttribute TryGetCssAttribute()
        {
            if (cssAttribute != null)
            {
                return cssAttribute.Value;
            }

            CssAttribute css = null;
            if (ControlAnatomy.GetPool(control.Kernel).TryGet(control.GetType(), out ControlAnatomy ca))
            {
                css = ca.Css;
            }
            else
            {
                // 尝试用控件类型直接获取特征
                css = Util.GetSingleAttribute<CssAttribute>(control.GetType(), true);
            }
            cssAttribute = new ClassNullable<CssAttribute>(css);
            return cssAttribute.Value;
        }

        #endregion

        /// <summary>
        /// 获取回发的javascript语句（以当前控件及给定参数回发）
        /// </summary>
        /// <param name="argument"></param>
        /// <returns></returns>
        public string GetPostBackJs(string argument)
        {
            return string.IsNullOrEmpty(argument)
                         ? String.Concat("Ea.pb(this,'", control.UniqueId, "')")
                         : String.Concat("Ea.pb(this,'", control.UniqueId, "','", JsUtil.Escape(argument), "')");
        }

        /// <summary>
        /// 获取回发的javascript语句（以当前控件及给定参数回发）
        /// </summary>
        /// <param name="confirm"></param>
        /// <param name="argument"></param>
        /// <returns></returns>
        public string GetConfirmPostBackJs(string confirm, string argument)
        {
            if (string.IsNullOrEmpty(confirm))
            {
                return GetPostBackJs(argument);
            }

            return string.IsNullOrEmpty(argument)
                         ? String.Concat("Ea.cpb('", JsUtil.Escape(confirm), "',this,'", control.UniqueId, "')")
                         : String.Concat("Ea.cpb('", JsUtil.Escape(confirm), "',this,'", control.UniqueId, "','", JsUtil.Escape(argument), "')");
        }

        /// <summary>
        /// 获取无事件回发的javascript语句（直接回发，不设定当前控件以及参数，不触发事件）
        /// </summary>
        /// <returns></returns>
        public string GetNoneventPostBackJs()
        {
            return "Ea.pb(this)";
        }

        /// <summary>
        /// 获取重载Js，重载不是重发，而是回到最初进入的状态
        /// </summary>
        /// <returns></returns>
        public string GetReloadJs()
        {
            return new JavascriptBuilder("$reload();").ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public string GetAlertJs(string content)
        {
            return string.Concat("Ea.alert('", JsUtil.Escape(content), "');");
        }

        #region 提示 Alert

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public string GetAlertJs(string content, string title)
        {
            return string.IsNullOrEmpty(title)
                ? string.Concat("Ea.alert('", JsUtil.Escape(content), "');")
                : string.Concat("Ea.alert('", JsUtil.Escape(content), "','", JsUtil.Escape(title), "');");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="contentHtml"></param>
        /// <returns></returns>
        public string GetAlertHtmlJs(string contentHtml)
        {
            return string.Concat("Ea.alert({html:'", JsUtil.Escape(contentHtml), "'});");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public string GetAlertHtmlJs(string content, string title)
        {
            return string.IsNullOrEmpty(title)
                ? string.Concat("Ea.alert({html:'", JsUtil.Escape(content), "');")
                : string.Concat("Ea.alert({html:'", JsUtil.Escape(content), "'},'", JsUtil.Escape(title), "');");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public string GetTopAlertHtmlJs(string content, string title)
        {
            return string.IsNullOrEmpty(title)
                ? string.Concat("(top.Ea||Ea).alert({html:'", JsUtil.Escape(content), "');")
                : string.Concat("(top.Ea||Ea).alert({html:'", JsUtil.Escape(content), "'},'", JsUtil.Escape(title), "');");
        }

        #endregion

        #region 轻提示 Toast

        /// <summary>
        /// 轻提示
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public string GetToastJs(string content)
        {
            return string.Concat("Ea.toast('", JsUtil.Escape(content), "');");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public string GetTopToastJs(string content)
        {
            return string.Concat("(top.Ea||Ea).toast('", JsUtil.Escape(content), "');");
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="title"></param>
        /// <param name="footMsg"></param>
        /// <returns></returns>
        public string GetForbidJs(string content, string title, string footMsg)
        {
            return string.Concat("Ea.forbid('", JsUtil.Escape(content), "','", JsUtil.Escape(title), "','", JsUtil.Escape(footMsg), "');");
        }

        #region 对话框

        /// <summary>
        /// 
        /// </summary>
        /// <param name="invoker"></param>
        /// <param name="urlBuilder"></param>
        /// <param name="size"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public string GetModalJs(string invoker, UrlBuilder urlBuilder, ModalSize size, ModalReturnAction action)
        {
            return new JavascriptBuilder()
                .Append("Ea.modal(")
                .String(urlBuilder.ToAbsoluteUrl(control.RunningContext, control.Request))
                .CommaString(size.ToString())
                .Comma(new ModalOptions().SetInvoker(invoker).SetOkAction(action).ToJson())
                .Append(")")
                .ToString();
        }

        #endregion
    }
}