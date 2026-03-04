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