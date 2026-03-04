using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyStringSelect<TData>: AbstractHtmlElementControl
    {
        private string propertyName;
        private string dataName;
        private readonly HtmlSelect<string> select;
        private readonly HtmlInputString input;

        /// <summary>
        /// 
        /// </summary>
        public PropertyStringSelect(): base(HtmlTag.Div)
        {
            AddCss(InputGroupCssName.InputGroup);

            Controls.Add(select = new HtmlSelect<string>());
            select.SortEnable = false;
            select.EnhancePluginEnable = false;

            Controls.Add(input = new HtmlInputString());
            input.IsShowClientId = true;
            select.NonselectValueHandler = delegate { return input.GetPostBackValue(); };
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyStringSelect(string propertyName): this()
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get { return propertyName; }
            set { propertyName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get { return dataName; }
            set { dataName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlSelect<string> Select
        {
            get => select;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            select.NonselectOptionEnable = true;
            select.NonselectOptionText = "指定值";

            select.AddAttribute(HtmlAttribute.Onchange, string.Format("$('#{0}').toggle(this.value=='{1}')", input.ClientId, WebUtil.SELECT_NONSELECT_OPTION_VALUE));

            TData target = DataContext.Get<TData>(dataName);
            string initialValue = Eval.Do<string>(Kernel, target, PropertyName);
            if (select.Options.Contains(initialValue))
            {
                select.InitialValue = initialValue;
                input.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            }

            input.InitialValue = initialValue;
        }

        #region IDataCollect 接口

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            string value;
            if (!select.TryGetPostBackValue(out value))
            {
                return;
            }

            TData target = DataContext.Get<TData>(dataName);
            Eval.SetProperty(Kernel, target, propertyName, value);
        }

        #endregion
    }
}
