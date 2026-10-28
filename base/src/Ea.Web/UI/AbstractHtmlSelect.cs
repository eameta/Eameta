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
using Ea.Net;
using Ea.Web.Css;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [HtmlTag(HtmlTag.Select)]
    public abstract class AbstractHtmlSelect<TValue> : AbstractHtmlElementControl, IFormControl
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private TValue initialValue;
        private ControlDataItemCollection<TValue> options;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractHtmlSelect()
            : base(HtmlTag.Select)
        {
        }

        /// <summary>
        /// 启用默认Css样式名
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool DefaultCssNameEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 启用增强形式（即bootstrap-select插件）
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnhancePluginEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 初始值
        /// </summary>
        [XmlIgnore]
        public virtual TValue InitialValue
        {
            get { return initialValue; }
            set
            {
                initialValue = value;
                InitialValueIsNull = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual bool InitialValueIsNull
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 初始值
        /// </summary>
        [XmlIgnore]
        public virtual TValue[] InitialValues
        {
            get;
            set;
        }


        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual bool Multiple
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ControlDataItemCollection<TValue> Options
        {
            get { return options ??= new ControlDataItemCollection<TValue>(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="value"></param>
        public void AddOption(string text, TValue value)
        {
            Options.Add(new ControlDataItem<TValue>(text, value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="value"></param>
        /// <param name="group"></param>
        public void AddOption(string text, TValue value, string group)
        {
            Options.Add(new ControlDataItem<TValue>(text, value, group));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="options"></param>
        public void AddOptions(IEnumerable<ControlDataItem<TValue>> options)
        {
            foreach(ControlDataItem<TValue> item in options)
            {
                Options.Add(item);
            }
        }

        /// <summary>
        /// 启用排序（默认启用）
        /// </summary>
        [XmlIgnoreValue(true)]
        public virtual bool SortEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected ControlDataItemCollection<TValue> GetOptions()
        {
            if (SortEnable)
            {
                Options.EnsureSorted();
            }
            return Options;
        }

        /// <summary>
        /// 禁用焦点
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool FocusDisable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool FocusInEnable
        {
            get { return !FocusDisable; }
        }

        /// <summary>
        /// 启用未选择选项
        /// </summary>
        public bool NonselectOptionEnable
        {
            get;
            set;
        }

        /// <summary>
        /// 未选择选项文本
        /// </summary>
        public AbstractText NonselectOptionText
        {
            get;
            set;
        }

        /// <summary>
        /// 未选择值处理方法
        /// </summary>
        [XmlIgnore]
        public Func<TValue> NonselectValueHandler
        {
            get;
            set;
        }

        /// <summary>
        /// 未选择值处理方法
        /// </summary>
        [XmlIgnore]
        public Func<TValue[]> NonselectValuesHandler
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlSelect<TValue> SetNonselectValue(TValue value)
        {
            NonselectValueHandler = delegate { return value; };
            return this;
        }

        /// <summary>
        /// 选项改变时自动回发
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsPostBackOnChanged
        {
            get;
            set;
        }

        /// <summary>
        /// 自定义回发脚本
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue("")]
        public string PostBackJs
        {
            get;
            set;
        }

        /// <summary>
        /// 选项改变时自动回发
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlSelect<TValue> SetIsPostBackOnChanged(bool value)
        {
            IsPostBackOnChanged = true;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool? PostBackValueEnable
        {
            get;
            set;
        }

        /// <summary>
        /// 是否支持搜索
        /// </summary>
        public bool LiveSearch
        {
            get;
            set;
        }

        /// <summary>
        /// 支持全选和取消全选按钮
        /// </summary>
        public bool DataActionsBox
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected bool GetEnablePostBackValue()
        {
            if (PostBackValueEnable.HasValue)
            {
                return PostBackValueEnable.Value;
            }

            PostBackValueEnableOptions enableOptions;
            return !TryGetOptions(out enableOptions) || enableOptions.Value;
        }

        #region 获取当前值

        /// <summary>
        /// 获取当前值，回发情况下，优先采用回发值。（没有绑定选项时，不要调用本方法，否则都是空值）
        /// </summary>
        /// <param name="nullPostBackHandler">空回发处理（比如控件不呈现时）</param>
        /// <returns></returns>
        public TValue GetCurrentValue(Func<TValue> nullPostBackHandler)
        {
            ArgumentValidation.CheckNull(nameof(nullPostBackHandler), nullPostBackHandler);
            OnBeforeGetCurrentValue();
            return InnerGetCurrentValue(nullPostBackHandler);
        }

        /// <summary>
        /// 获取当前值，回发情况下，优先采用回发值。（没有绑定选项时，不要调用本方法，否则都是空值）
        /// </summary>
        /// <param name="nullPostBackValue">空回发处理值（比如控件不呈现时）</param>
        /// <returns></returns>
        public TValue GetCurrentValue(TValue nullPostBackValue)
        {
            OnBeforeGetCurrentValue();
            return InnerGetCurrentValue(delegate { return nullPostBackValue; });
        }

        /// <summary>
        /// 获取当前值，回发情况下，优先采用回发值。（没有绑定选项时，不要调用本方法，否则都是空值）
        /// </summary>
        /// <returns></returns>
        public TValue GetCurrentValue()
        {
            OnBeforeGetCurrentValue();
            return InnerGetCurrentValue(delegate { return default(TValue); });
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual void OnBeforeGetCurrentValue()
        {
        }

        /// <summary>
        /// 获取当前值，回发情况下，优先采用回发值。
        /// </summary>
        /// <param name="nullPostBackHandler">空回发处理（比如控件不呈现时）</param>
        /// <returns></returns>
        protected virtual TValue InnerGetCurrentValue(Func<TValue> nullPostBackHandler)
        {
            TValue value;
            if (IsPostBack && GetEnablePostBackValue())
            {
                if (!TryGetPostBackValue(out value))
                {
                    // 处理空回发的情况
                    value = nullPostBackHandler();
                }
            }
            else
            {
                value = InitialValue;
            }

            // 允许不选择时，当前值可以为空
            if (value == null && NonselectOptionEnable)
            {
                return value;
            }

            ControlDataItem<TValue> firstOption = null;
            foreach (ControlDataItem<TValue> option in GetOptions())
            {
                if (firstOption == null)
                {
                    firstOption = option;
                }
                if (Equals(value, option.Value))
                {
                    return value;
                }
            }

            if (NonselectOptionEnable && NonselectValueHandler != null)
            {
                return NonselectValueHandler();
            }

            return firstOption != null ? firstOption.Value : nullPostBackHandler();
        }

        #endregion

        #region 获取回发值

        #region 尝试获取回发值

        /// <summary>
        /// 尝试获取回发值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out TValue value)
        {
            if (IsPostBack)
            {
                string valueString;
                if (Form.TryGetString(UniqueId, out valueString))
                {
                    if (valueString == WebUtil.SELECT_NONSELECT_OPTION_VALUE)
                    {
                        if (NonselectValueHandler != null)
                        {
                            value = NonselectValueHandler();
                        }
                        else
                        {
                            // 未选择，且无默认值
                            value = default(TValue);
                            return false;
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(valueString))
                        {
                            value = default(TValue);
                        }
                        else
                        {
                            value = Kernel.Plain.Deserialize<TValue>(valueString);
                        }
                    }
                    return true;
                }
            }

            value = default(TValue);
            return false;
        }

        /// <summary>
        /// 尝试获取回发值
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out TValue[] values)
        {
            if (IsPostBack)
            {
                string valueString;
                if (Form.TryGetString(UniqueId, out valueString))
                {
                    if (valueString == WebUtil.SELECT_NONSELECT_OPTION_VALUE)
                    {
                        if (NonselectValuesHandler != null)
                        {
                            values = NonselectValuesHandler();
                        }
                        else
                        {
                            // 未选择，且无默认值
                            values = null;
                            return false;
                        }
                    }
                    else
                    {
                        values = Kernel.Plain.Deserialize<TValue[]>(valueString);
                    }
                    return true;
                }
            }

            values = default(TValue[]);
            return false;
        }

        #endregion

        #region 直接获取回发值

        /// <summary>
        /// 直接获取回发值，空回发（比如控件未呈现）时采用预设值。
        /// </summary>
        /// <returns></returns>
        public TValue GetPostBackValue()
        {
            string valueString = Form.GetString(UniqueId);
            return valueString == WebUtil.SELECT_NONSELECT_OPTION_VALUE
                         ? (NonselectValueHandler == null ? default(TValue): NonselectValueHandler())
                         : Kernel.Plain.Deserialize<TValue>(valueString);
        }

        /// <summary>
        /// 直接获取回发值，空回发（比如控件未呈现）时采用预设值。
        /// </summary>
        /// <param name="_default"></param>
        /// <returns></returns>
        public TValue GetPostBackValue(TValue _default)
        {
            string valueString = null;
            try
            {
                valueString = Form.GetString(UniqueId);
                return valueString == WebUtil.SELECT_NONSELECT_OPTION_VALUE
                             ? (NonselectValueHandler == null ? default(TValue) : NonselectValueHandler())
                             : Kernel.Plain.Deserialize<TValue>(valueString);
            }
            catch(Exception ex)
            {
                Logger.Warn(BuildMsgFailGetPostBackValue<TValue>(valueString), ex);
                return _default;
            }
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (LiveSearch)
            {
                IsShowClientId = true;
            }
            if (EnhancePluginEnable)
            {
                CssName.Remove(FormCssName.FormSelect);
                AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".selectpicker();"));
            }
            else
            {
                if (DefaultCssNameEnable)
                {
                    CssName.Add(FormCssName.FormSelect);
                }
            }
        }

        #region 呈现

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            if (IsDesigningControl)
            {
                AddCss(FormCssName.FormSelect);
                if (Multiple)
                {
                    // 用插件时，多选的样式也与单选一致
                    if (!EnhancePluginEnable)
                    {
                        attributes.Add(HtmlAttribute.Multiple, HtmlAttributeValue.ON);
                    }
                }
                return;
            }

            attributes.Add(HtmlAttribute.Name, UniqueId);
            if (Multiple)
            {
                attributes.Add(HtmlAttribute.Multiple, HtmlAttributeValue.ON);
            }
            if (IsPostBackOnChanged && !IsDesigningControl)
            {
                attributes.Add(HtmlAttribute.Onchange, string.IsNullOrEmpty(PostBackJs) ? Script.GetNoneventPostBackJs() : PostBackJs);
            }
            if (LiveSearch)
            {
                attributes.Add("data-live-search", "true");
            }
            if (DataActionsBox)
            {
                attributes.Add("data-actions-box", "true");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            // 未选择选项
            if (NonselectOptionEnable)
            {
                if (NonselectValueHandler != null)
                {
                    // 取值处理器可能读取不到请求参数（如非回发首次呈现时），此时退化为未选择选项的魔数值，
                    // 与 NonselectValueHandler 为 null 的情形保持一致，避免渲染时抛出异常
                    string nonselectValueString;
                    try
                    {
                        nonselectValueString = Kernel.Plain.Serialize(NonselectValueHandler());
                    }
                    catch (Exception ex)
                    {
                        Logger.Debug("Fail to get the nonselect option value, fall back to the nonselect option value constant.", ex);
                        nonselectValueString = WebUtil.SELECT_NONSELECT_OPTION_VALUE;
                    }
                    writer.AddAttribute(HtmlAttribute.Value, nonselectValueString);
                }
                else
                {
                    writer.AddAttribute(HtmlAttribute.Value, WebUtil.SELECT_NONSELECT_OPTION_VALUE);
                }
                writer.RenderBeginTag(HtmlTag.Option);
                if (NonselectOptionText != null)
                {
                    string text = NonselectOptionText.Get(RunningContext);
                    if (!string.IsNullOrEmpty(text))
                    {
                        HttpUtil.HtmlEncode(text, writer);
                    }
                }
                writer.RenderEndTag();
            }

            if (GetOptions().Count <= 0)
            {
                return;
            }

            // 默认选中值
            HashSet<string> currentValueStrings = new HashSet<string>();
            if (IsPostBack && GetEnablePostBackValue())
            {
                if (Multiple)
                {
                    CUtil.BatchAdd(currentValueStrings, Form.GetValues(UniqueId));
                }
                else
                {
                    string currentValueString;
                    if (Form.TryGetString(UniqueId, out currentValueString))
                    {
                        currentValueStrings.Add(currentValueString);
                    }
                    else
                    {
                        currentValueStrings.Add(Kernel.Plain.Serialize(InitialValue));
                    }
                }
            }
            else
            {
                if (Multiple)
                {
                    if (InitialValues != null)
                    {
                        foreach(TValue value in InitialValues)
                        {
                            currentValueStrings.Add(Kernel.Plain.Serialize(value));
                        }
                    }
                }
                else
                {
                    string currentValueString = InitialValueIsNull ? WebUtil.SELECT_NONSELECT_OPTION_VALUE : Kernel.Plain.Serialize(InitialValue);
                    currentValueStrings.Add(currentValueString);
                }
            }

            string currentGroup = null;
            foreach (ControlDataItem<TValue> option in GetOptions())
            {
                if (!string.IsNullOrEmpty(option.Group))
                {
                    if (currentGroup != option.Group)
                    {
                        if (currentGroup != null)
                        {
                            writer.RenderEndTag();
                        }
                        currentGroup = option.Group;
                        writer.AddAttribute("label", currentGroup);
                        writer.RenderBeginTag("optgroup");
                    }
                }

                string valueString = Kernel.Plain.Serialize(option.Value);
                writer.AddAttribute(HtmlAttribute.Value, valueString);
                if (currentValueStrings.Contains(valueString))
                {
                    writer.AddAttribute(HtmlAttribute.Selected, null);
                }
                if (!string.IsNullOrEmpty(option.Subtext))
                {
                    writer.AddAttribute("data-subtext", option.Subtext);
                }
                if (!string.IsNullOrEmpty(option.Content))
                {
                    writer.AddAttribute("data-content", option.Content);
                }
                writer.RenderBeginTag(HtmlTag.Option);
                if (option.TextEncoded)
                {
                    writer.Write(option.Text);
                }
                else
                {
                    HttpUtil.HtmlEncode(option.Text, writer);
                }
                writer.RenderEndTag();
            }

            if (!string.IsNullOrEmpty(currentGroup))
            {
                writer.RenderEndTag();
            }
        }

        #endregion
    }
}