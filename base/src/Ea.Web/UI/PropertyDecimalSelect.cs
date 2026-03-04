using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyDecimalSelect<TData>: Control
    {
        private readonly HtmlSelect<decimal> select;
        private readonly HtmlInputDecimal input;

        /// <summary>
        /// 
        /// </summary>
        public PropertyDecimalSelect()
        {
            HtmlDiv group = new HtmlDiv().AddCss(InputGroupCssName.InputGroup).AppendTo<HtmlDiv>(Controls);

            group.Controls.Add(select = new HtmlSelect<decimal>());
            select.EnhancePluginEnable = false;
            select.AddCss(FormCssName.FormSelect, FlexCssName.FlexGrow0, SizingCssName.WAuto);

            group.Controls.Add(input = new ());
            input.IsShowClientId = true;
            select.NonselectValueHandler = delegate { return input.GetPostBackValue(); };
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyDecimalSelect(string propertyName): this()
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

            select.NonselectOptionEnable = true;
            select.NonselectOptionText = GetString(UsualText.Specified);

            select.Options.Add(new ControlDataItem<decimal>(0.ToString(), 0));
            select.Options.Add(new ControlDataItem<decimal>(GetString(UsualText.Max), decimal.MaxValue));
            select.Options.Add(new ControlDataItem<decimal>(GetString(UsualText.Min), decimal.MinValue));
            select.AddAttribute(HtmlAttribute.Onchange, string.Format("$('#{0}').toggle(this.value=='{1}')", input.ClientId, WebUtil.SELECT_NONSELECT_OPTION_VALUE));

            TData target = DataContext.Get<TData>(DataName);
            decimal initialValue = Eval.Do<decimal>(Kernel, target, PropertyName);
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
            decimal value;
            if (!select.TryGetPostBackValue(out value))
            {
                return;
            }

            TData target = DataContext.Get<TData>(DataName);
            Eval.SetProperty(Kernel, target, PropertyName, value);
        }

        #endregion
    }
}
