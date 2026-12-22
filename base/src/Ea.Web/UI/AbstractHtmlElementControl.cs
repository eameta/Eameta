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

using System.Collections.Generic;
using Ea.Data;
using Ea.Expressive;
using Ea.Json;
using Ea.UI;
using Ea.Web.Css;
using Ea.Web.Data.Island;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 支持元数据型样式（自定义样式）的HTML元素控件基类
    /// </summary>
    [MetaCss]
    public abstract class AbstractHtmlElementControl : Control
    {
        // 注意：CALC_JS / CALC_JS_MIN 必须是"函数表达式"（以 }) 结尾，不能带结尾分号），
        // 调用方会在其后面拼接实参构成立即调用，例如 (function(...){...})(element, fields, instruction);
        // 若这里多写一个分号，生成的就是"函数表达式语句 + 逗号表达式"，注册代码永远不会执行。
        const string CALC_JS = @"(function(element, dataKeyFields, instruction){
  if (!Ea.Island) {if (window.console) console.warn('Ea.Island is not initialized, dynamic visible condition skipped.');return;}
  function toggle(value) {if (value) $(element).show(); else $(element).hide();}
  $.each(dataKeyFields, function(){ Ea.Island.calc(this.entitySn, this.dataId, this.fields, instruction, toggle);});
})";
        // 采用https://www.htool.com/dev/js.html的Yui压缩，注意去掉最后加的分号！！！
        const string CALC_JS_MIN = "(function(b,a,c){if(!Ea.Island){if(window.console){console.warn('Ea.Island is not initialized, dynamic visible condition skipped.')}return}function d(e){if(e){$(b).show()}else{$(b).hide()}}$.each(a,function(){Ea.Island.calc(this.entitySn,this.dataId,this.fields,c,d)})})";

        const string STYLE_JS = @"(function(s) {
    // 获取当前正在执行的 script 标签（引用不会改变，用 const）
    const currentScript = currentScript||document.currentScript;

    // 创建 <style> 标签（引用不会改变，用 const）
    const style = document.createElement('style');
    
    // 设置 nonce
    style.nonce = currentScript.nonce;
    
    // 注入样式内容
    style.textContent = s;

    // 将 <style> 标签插入到当前 <script> 标签的后面
    if (currentScript.parentNode) {
        currentScript.parentNode.insertBefore(style, currentScript.nextSibling);
    }
})";
        // 采用https://www.htool.com/dev/js.html的UglifyJS压缩，注意去掉最后加的分号！！！
        internal const string STYLE_JS_MIN = "(function(n){const t=currentScript||document.currentScript,i=document.createElement(\"style\");t.nonce&&(i.nonce=t.nonce);i.textContent=n;t.parentNode&&t.parentNode.insertBefore(i,t.nextSibling)})";

        private HtmlAttributes attributes;
        private HtmlInlineCssStyle style;
        private CssName cssName;

        bool enforceShowClientId;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        protected AbstractHtmlElementControl(HtmlTag tag)
        {
            Tag = tag;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractHtmlElementControl(HtmlTag tag, DataResourceCreatingType dataResourceCreatingType)
            : base(dataResourceCreatingType)
        {
            Tag = tag;
        }

        /// <summary>
        /// 
        /// </summary>
        protected HtmlTag Tag
        {
            get;
        }

        /// <summary>
        /// 属性集合
        /// </summary>
        public virtual HtmlAttributes Attributes
        {
            get { return attributes ??= new HtmlAttributes(this); }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                attributes = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddAttribute(HtmlAttribute key, string value)
        {
            Attributes.Add(key, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddAttribute(string name, string value)
        {
            Attributes.Add(name, value);
            return this;
        }

        #region 内嵌样式相关

        /// <summary>
        /// 
        /// </summary>
        public virtual HtmlInlineCssStyle Style
        {
            get { return style ??= new HtmlInlineCssStyle(); }
            set { style = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddStyle(string name, string value)
        {
            Style.Add(name, value);
            return this;
        }

        /// <summary>
        /// 加入样式，数值单位为rem
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddStyle(string name, int value)
        {
            Style.Add(name, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddStyle(HtmlStyle key, string value)
        {
            Style.Add(key, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddStyle(HtmlStyle key, int value)
        {
            Style.Add(key, value);
            return this;
        }

        /// <summary>
        /// 当前文本对齐方式
        /// </summary>
        [XmlIgnoreValue(TextAlign.Auto)]
        public TextAlign TextAlign
        {
            get;
            set;
        }

        /// <summary>
        /// 设置文本对齐方式
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl SetTextAlign(TextAlign value)
        {
            TextAlign = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual TextAlign GetTextAlign()
        {
            return TextAlign;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TextCssName? TextAlignToCssName(TextAlign value)
        {
            switch (value)
            {
                case TextAlign.Left:
                    return TextCssName.TextStart;

                case TextAlign.Center:
                    return TextCssName.TextCenter;

                case TextAlign.Right:
                    return TextCssName.TextEnd;
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl SetStyleWidthRem(int value)
        {
            if (value > 0)
            {
                Style.Add(HtmlStyle.Width, string.Format("{0}rem", value));
            }

            return this;
        }

        /// <summary>
        /// 内嵌样式表，该样式表可以替换为$为控件Id，避免名字污染
        /// </summary>
        [AdvancedProperty]
        [XmlElement(true)]
        [XmlIgnoreValue("")]
        public string InbuiltCss
        {
            get;
            set;
        }

        #endregion

        #region 类名相关

        /// <summary>
        /// Css样式名（支持多样式名称）
        /// </summary>
        public virtual CssName CssName
        {
            get
            {
                if (cssName == null)
                {
                    cssName = new CssName();
                    OnCssNameCreated(cssName);
                }
                return cssName;
            }
            set
            {
                cssName = value;
                if (cssName != null)
                {
                    OnCssNameCreated(cssName);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected virtual void OnCssNameCreated(CssName value)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="className"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddCss(string className)
        {
            ArgumentValidation.CheckEmpty(nameof(className), className);
            CssName.Add(className);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddCss(params object[] classNames)
        {
            CssName.Add(classNames);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="precondition"></param>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddCss(bool precondition, params object[] classNames)
        {
            if (precondition)
            {
                CssName.Add(classNames);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl AddCss(IEnumerable<object> classNames)
        {
            CssName.Add(classNames);
            return this;
        }

        #endregion

        /// <summary>
        /// 获取焦点
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool IsFocus
        {
            get;
            set;
        }

        /// <summary>
        /// 前面空格
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool SpaceAhead
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl SetSpaceAhead(bool value)
        {
            SpaceAhead = value;
            return this;
        }

        /// <summary>
        /// 后面空格
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool SpaceBehind
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl SetSpaceBehind(bool value)
        {
            SpaceBehind = value;
            return this;
        }

        /// <summary>
        /// 动态可见条件
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression))]
        public Expression DynamicVisibleCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 前置Js脚本
        /// </summary>
        [XmlIgnoreValue("")]
        [XmlElement(true)]
        [AdvancedProperty]
        public string BeforeJs
        {
            get;
            set;
        }

        /// <summary>
        /// 后置Js脚本
        /// </summary>
        [XmlIgnoreValue("")]
        [XmlElement(true)]
        [AdvancedProperty]
        public string AfterJs
        {
            get;
            set;
        }

        #region Data类属性，Bootstrap用于绑定动作

        /// <summary>
        /// data-bs-toggle
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(UI.DataToggle.None)]
        public DataToggle DataToggleType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl SetDataToggle(DataToggle value)
        {
            DataToggleType = value;
            return this;
        }

        /// <summary>
        /// data-bs-toggle
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue("")]
        public string DataToggle
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl SetDataToggle(string value)
        {
            DataToggle = value;
            return this;
        }

        /// <summary>
        /// data-target
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue("")]
        public string DataTarget
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlElementControl SetDataTarget(string value)
        {
            DataTarget = value;
            return this;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (IsFocus)
            {
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".focus();"));
            }

            if (!Expression.IsNullOrEmpty(DynamicVisibleCondition))
            {
                // 动态可见性
                ExpressionContext expressionContext = CreateExpressionContext();
                bool dynamicVisible = DynamicVisibleCondition.Evaluate<bool>(RunningContext, expressionContext);
                if (!dynamicVisible)
                {
                    AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                }

                // 分析处理表达式
                // 1. 获取涉及的表数据。
                // 2. 除数据岛中的变量外，其余的参数和变量皆展平处理。
                IDataIsland dataIsland = RunningContext.NullSafeGetDataIsland();
                if (dataIsland != null)
                {
                    Dictionary<DataKey, HashSet<string>> dataKeyFieldsMap;
                    IslandCalcInstruction islandCalcInstruction = DynamicVisibleCondition.ToIslandCalc(RunningContext, expressionContext, dataIsland, out dataKeyFieldsMap);
                    JsonArray dataKeyFieldsJson = new JsonArray();
                    foreach(KeyValuePair<DataKey, HashSet<string>> pair in dataKeyFieldsMap)
                    {
                        dataKeyFieldsJson.Add(new JsonObject()
                            .AddValue("entitySn", pair.Key.EntitySn)
                            .AddValue("dataId", pair.Key.Id.ToString())
                            .Add("fields", new JsonArray().AddRange(pair.Value)));
                    }

                    // 客户端脚本需要按控件标识选中元素
                    IsShowClientId = true;
                    Script.RegisterAfterJs(BuildDynamicVisibleScript(ClientId, dataKeyFieldsJson, JsonUtil.Serialize(Kernel, islandCalcInstruction)));
                }
            }

            // 内嵌样式表
            if (!string.IsNullOrEmpty(InbuiltCss))
            {
                JavascriptBuilder js = new JavascriptBuilder(STYLE_JS_MIN)
                    .Append("(")
                    .Append(System.Text.Json.JsonSerializer.Serialize(CssMin.Minify(InbuiltCss.Replace("$", "#" + ClientId))))
                    .Append(");");
                Script.RegisterBeforeJs(js, useCurrentScript: true);
                enforceShowClientId = true;
            }

            if (!string.IsNullOrEmpty(BeforeJs))
            {
                Script.RegisterBeforeJs(BeforeJs);
            }

            if (!string.IsNullOrEmpty(AfterJs))
            {
                Script.RegisterAfterJs(AfterJs);
            }
        }

        /// <summary>
        /// 构建动态可见条件的客户端注册脚本
        /// </summary>
        /// <remarks>
        /// <see cref="CALC_JS_MIN"/> 是函数表达式（不含结尾分号），本方法在其后拼接实参形成立即调用。
        /// </remarks>
        /// <param name="clientId">控件的客户端标识</param>
        /// <param name="dataKeyFields">涉及的数据标识与字段集合</param>
        /// <param name="instruction">表达式估值指令</param>
        /// <returns>可直接注册的脚本语句</returns>
        internal static string BuildDynamicVisibleScript(string clientId, JsonArray dataKeyFields, JsonNode instruction)
        {
            ArgumentValidation.CheckEmpty(nameof(clientId), clientId);
            ArgumentValidation.CheckNull(nameof(dataKeyFields), dataKeyFields);
            ArgumentValidation.CheckNull(nameof(instruction), instruction);

            return new JavascriptBuilder(CALC_JS_MIN)
                .Append("($('#").Append(clientId).Append("')")
                .Comma(dataKeyFields)
                .Comma(instruction)
                .Append(");")
                .ToString();
        }

        /// <summary>
        /// 呈现前准备Html属性值，仅用于绑定一些静态的属性值，动态属性值的绑定，应放在PreRender中。
        /// 对于设计时的属性值绑定，也建议放在本方法中，因为设计时不会运行PreRender方法。
        /// </summary>
        /// <param name="value"></param>
        protected virtual void PrepareAttributeJustRender(HtmlAttributes value)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (SpaceAhead)
            {
                writer.Write(Formatter.SPACE_CHAR);
            }

            if (IsShowClientId || IsDesignable || enforceShowClientId)
            {
                writer.AddAttribute(HtmlAttribute.Id, ClientId);
            }

            PrepareAttributeJustRender(Attributes);
            Attributes.RenderAddAllAttribute(RunningContext, this, writer);

            // 处理class（样式名称）
            string _cssName = ExecuteCssName();
            // 特殊处理文本对齐样式，用于快速默认对齐方式，比如：在字段上定义的默认对齐方式
            TextAlign textAlign = GetTextAlign();
            if (textAlign != TextAlign.Auto)
            {
                var textAlignCssName = TextAlignToCssName(textAlign);
                if (textAlignCssName.HasValue)
                {
                    _cssName = CssUtil.JoinName(_cssName, CssName.ToString(RunningContext, textAlignCssName.Value));
                }
            }
            if (!string.IsNullOrEmpty(_cssName))
            {
                writer.AddAttribute(HtmlAttribute.Class, _cssName);
            }

            // 处理内嵌样式
            if (style != null)
            {
                style.InternalAddAttribute(RunningContext, Request, writer);
            }

            if (FocusInEnable)
            {
                writer.AddAttribute(WebUtil.ATTRIBUTE_EA_FOCUS, Plain.Serialize(writer.TakeFocusIndex()));
                if (EnableFocusOut)
                {
                    writer.AddAttribute("onkeyup", "$fu(event)");
                    writer.AddAttribute("onkeydown", "$fd(event)");
                }
            }
            // tabindex导致页面的html冗余，尝试去掉
            // else
            //{
                //writer.AddAttribute(HtmlAttribute.Tabindex, "-1");
            //}

            if (!string.IsNullOrEmpty(DataToggle))
            {
                writer.AddAttribute("data-bs-toggle", DataToggle);
            }
            else if (DataToggleType != UI.DataToggle.None)
            {
                writer.AddAttribute("data-bs-toggle", DataToggleType.ToString().ToLower());
            }

            if (!string.IsNullOrEmpty(DataTarget))
            {
                writer.AddAttribute("data-bs-target", DataTarget);
            }

            RenderBeginTag(writer);
            try
            {
                RenderChildren(writer);
            }
            finally
            {
                // 确保标签闭合
                writer.RenderEndTag();
            }

            if (SpaceBehind)
            {
                writer.Write(Formatter.SPACE_CHAR);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual string ExecuteCssName()
        {
            return CssName.Execute(RunningContext, this);
        }

        /// <summary>
        /// 呈现开始标签
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderBeginTag(HtmlWriter writer)
        {
            writer.RenderBeginTag(Tag);
        }

        #region 设计时呈现

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            // 内嵌样式表
            if (!string.IsNullOrEmpty(InbuiltCss))
            {
                writer.TryAddNonce();
                writer.RenderBeginTag(HtmlTag.Style);
                writer.WriteLine(CssMin.Minify(InbuiltCss.Replace("$", "#" + ClientId)));
                writer.RenderEndTag();
                enforceShowClientId = true;
            }

            if (SpaceAhead)
            {
                writer.Write(Formatter.SPACE_CHAR);
            }

            if (IsShowClientId || IsDesignable || enforceShowClientId)
            {
                writer.AddAttribute(HtmlAttribute.Id, ClientId);
            }

            PrepareAttributeJustRender(Attributes);
            Attributes.RenderAddAllAttribute(RunningContext, this, writer);

            // 处理class（样式名称）
            string _cssName = ExecuteCssName();
            // 特殊处理文本对齐样式，用于快速默认对齐方式，比如：在字段上定义的默认对齐方式
            TextAlign textAlign = GetTextAlign();
            if (textAlign != TextAlign.Auto)
            {
                var textAlignCssName = TextAlignToCssName(textAlign);
                if (textAlignCssName.HasValue)
                {
                    _cssName = CssUtil.JoinName(_cssName, CssName.ToString(RunningContext, textAlignCssName.Value));
                }
            }
            if (!string.IsNullOrEmpty(_cssName))
            {
                writer.AddAttribute(HtmlAttribute.Class, _cssName);
            }

            // 处理内嵌样式
            if (style != null)
            {
                style.InternalAddAttribute(RunningContext, Request, writer);
            }

            // Visible处理为隐藏
            if (!Visible)
            {
                writer.AddStyleAttribute(HtmlStyle.Display, HtmlStyleValue.NONE);
            }

            if (FocusInEnable)
            {
                writer.AddAttribute(WebUtil.ATTRIBUTE_EA_FOCUS, Plain.Serialize(writer.TakeFocusIndex()));
            }

            if (!string.IsNullOrEmpty(DataToggle))
            {
                writer.AddAttribute("data-bs-toggle", DataToggle);
            }
            else if (DataToggleType != UI.DataToggle.None)
            {
                writer.AddAttribute("data-bs-toggle", DataToggleType.ToString().ToLower());
            }

            if (!string.IsNullOrEmpty(DataTarget))
            {
                writer.AddAttribute("data-bs-target", DataTarget);
            }

            RenderBeginTag(writer);
            RenderChildrenOnDesigning(writer);
            writer.RenderEndTag();

            if (SpaceBehind)
            {
                writer.Write(Formatter.SPACE_CHAR);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderChildrenOnDesigning(HtmlWriter writer)
        {
            RenderChildren(writer);
        }

        #endregion

        /// <summary>
        /// 允许焦点进入
        /// </summary>
        protected virtual bool FocusInEnable
        {
            get { return false; }
        }

        /// <summary>
        /// 允许自动移出焦点
        /// </summary>
        protected virtual bool EnableFocusOut
        {
            get { return true; }
        }
    }
}