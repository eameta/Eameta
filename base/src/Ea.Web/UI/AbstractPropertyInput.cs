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

using Ea.Data;
using Ea.Data.Validating;
using Ea.PlainSerialization;

namespace Ea.Web.UI
{
    /// <summary>
    /// 属性值编辑框基类（自动绑定属性值，并提供数据收集接口）
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public abstract class AbstractPropertyInput<TData, TValue> : AbstractHtmlInputValue<TValue>
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractPropertyInput() : this(null, HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        protected AbstractPropertyInput(string propertyName) : this(propertyName, HtmlInputType.Text)
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="inputType"></param>
        protected AbstractPropertyInput(string propertyName, HtmlInputType inputType): base(inputType)
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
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

            TData target = DataContext.Get<TData>(DataName);
            object value = Eval.Do(Kernel, target, PropertyName);
            if (value != null)
            {
                InitialValue = (TValue)value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            try
            {
                TValue value;
                if (!TryGetPostBackValue(out value))
                {
                    return;
                }

                TData target = DataContext.Get<TData>(DataName);
                Eval.SetProperty(Kernel, target, PropertyName, value);
            }
            catch (PlainSerializationException ex)
            {
                ValidatingException validatingException = new ValidatingException($"【{GetPropertyString<TData>(PropertyName)}】的输入格式错误。", ex);
                Script.RegisterAfterJs(Script.GetAlertHtmlJs(validatingException.Message, "数据验证失败"));
                AddCss(FormCssName.IsInvalid);
                InvalidMessage = validatingException.Message;
            }
        }
    }
}