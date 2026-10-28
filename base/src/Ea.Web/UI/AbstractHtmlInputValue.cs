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

using Ea.Net;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractHtmlInputValue<TV>: AbstractHtmlInput
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private ControlDataItemCollection<TV> dataList;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractHtmlInputValue(): this(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        protected AbstractHtmlInputValue(HtmlInputType type)
            : base(type)
        {
        }

        /// <summary>
        /// 初始值
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicInitialValue))]
        public virtual TV InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 空白输入代表的值
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicEnableEmptyInput))]
        public virtual TV EmptyInputValue
        {
            get;
            set;
        }

        /// <summary>
        /// 数据列表
        /// </summary>
        public ControlDataItemCollection<TV> DataList
        {
            get => dataList ??= new ControlDataItemCollection<TV>();
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string InvalidMessage
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Autocomplete
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            attributes.Add(HtmlAttribute.Name, UniqueId);
            if (DataList.Count > 0)
            {
                attributes.Add("list", JoinClientId(ClientId, "list"));
            }
            attributes.Add(HtmlAttribute.AutoComplete, Autocomplete ? "on" : "off");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            string valueString;
            if (IsPostBack && GetEnablePostBackValue())
            {
                if (!Form.TryGetString(UniqueId, out valueString))
                {
                    // 控件可能有变化，比如TabControl标签变化，导致虽然是回发，但没有回发值
                    // 这种情况下，还是应该用初始值
                    if (EmptyInputEnable)
                    {
                        valueString = String.Empty;
                    }
                    else
                    {
                        valueString = SerializeValue(InitialValue);
                    }
                }
            }
            else
            {
                if (EmptyInputEnable && object.Equals(InitialValue, EmptyInputValue))
                {
                    valueString = String.Empty;
                }
                else
                {
                    valueString = SerializeValue(InitialValue);
                }
            }

            if (!string.IsNullOrEmpty(valueString))
            {
                Attributes.Add(HtmlAttribute.Value, valueString);
            }

            base.Render(writer);

            //
            if (DataList.Count > 0)
            {
                writer.AddAttribute(HtmlAttribute.Id, JoinClientId(ClientId, "list"));
                writer.RenderBeginTag("datalist");

                foreach (ControlDataItem<TV> dataItem in DataList)
                {
                    writer.AddAttribute(HtmlAttribute.Value, Kernel.Plain.Serialize(dataItem.Value));
                    writer.RenderBeginTag(HtmlTag.Option);
                    HttpUtil.HtmlEncode(dataItem.Text, writer);
                    // option
                    writer.RenderEndTag();
                }

                // datalist
                writer.RenderEndTag();
            }

            if (!string.IsNullOrEmpty(InvalidMessage))
            {
                writer.AddAttribute(HtmlAttribute.Class, "invalid-tooltip");
                writer.RenderBeginTag(HtmlTag.Div);
                HttpUtil.HtmlEncode(InvalidMessage, writer);
                // div
                writer.RenderEndTag();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public TV GetCurrentValue()
        {
            if (IsPostBack && GetEnablePostBackValue())
            {
                if (EmptyInputEnable)
                {
                    string valueString;
                    if (Form.TryGetString(UniqueId, out valueString))
                    {
                        if (String.IsNullOrEmpty(valueString))
                        {
                            return EmptyInputValue;
                        }
                        else
                        {
                            return Kernel.Plain.Deserialize<TV>(valueString);
                        }
                    }
                    else
                    {
                        return InitialValue;
                    }
                }
                else
                {
                    TV value;
                    if (Form.TryGet<TV>(UniqueId, out value))
                    {
                        return value;
                    }
                    else
                    {
                        // 控件可能有变化，比如TabControl标签变化，导致虽然是回发，但没有回发值
                        // 这种情况下，还是应该用初始值
                        return InitialValue;
                    }
                }
            }
            else
            {
                return InitialValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out TV value)
        {
            if(IsPostBack)
            {
                if (EmptyInputEnable)
                {
                    string valueString;
                    if (Form.TryGetString(UniqueId, out valueString))
                    {
                        if (string.IsNullOrWhiteSpace(valueString))
                        {
                            value = EmptyInputValue;
                        }
                        else
                        {
                            value = DeserializeValue(valueString);
                        }
                        return true;
                    }
                }
                else
                {
                    string valueString;
                    if (Form.TryGetString(UniqueId, out valueString))
                    {
                        value = DeserializeValue(valueString);
                        return true;
                    }
                    value = default(TV);
                    return false;
                }
            }

            value = default(TV);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public TV GetPostBackValue()
        {
            if (EmptyInputEnable)
            {
                string valueString;
                if (Form.TryGetString(UniqueId, out valueString))
                {
                    if (String.IsNullOrEmpty(valueString))
                    {
                        return EmptyInputValue;
                    }
                    else
                    {
                        return DeserializeValue(valueString);
                    }
                }
            }
            return DeserializeValue(Form.GetString(UniqueId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_default"></param>
        /// <returns></returns>
        public TV GetPostBackValue(TV _default)
        {
            try
            {
                return GetPostBackValue();
            }
            catch (Exception ex)
            {
                Logger.Warn(BuildMsgFailGetPostBackValue<TV>(), ex);
                return default(TV);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valueString"></param>
        /// <returns></returns>
        protected virtual TV DeserializeValue(string valueString)
        {
            try
            {
                return Kernel.Plain.Deserialize<TV>(valueString);
            }
            catch (Exception ex)
            {
                // 尝试去掉首尾空格再试一次，增强容错性
                if (valueString.StartsWith(' ') || valueString.EndsWith(' '))
                {
                    string valueString2 = valueString.Trim();
                    try
                    {
                        return Kernel.Plain.Deserialize<TV>(valueString2);
                    }
                    catch (Exception ex2)
                    {
                        throw new ValidatingException(BuildMsgFailGetPostBackValue<TV>(valueString), ex2);
                    }
                }
                throw new ValidatingException(BuildMsgFailGetPostBackValue<TV>(valueString), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected virtual string SerializeValue(TV value)
        {
            return Kernel.Plain.Serialize(value);
        }
    }
}
