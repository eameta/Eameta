using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int32SelectInput: Control
    {
        const string JS = @"(function(select, input, nonselect){
  function fn() { input.toggle(select.val()===nonselect); }
  select.on('change', fn);
  fn();
})";

        private readonly HtmlSelect<int> select;
        private readonly HtmlInputInt32 input;

        /// <summary>
        /// 
        /// </summary>
        public Int32SelectInput()
        {
            HtmlDiv group = new HtmlDiv().AddCss(InputGroupCssName.InputGroup).AppendTo<HtmlDiv>(Controls);

            group.Controls.Add(select = new HtmlSelect<int>());
            select.AddCss(FormCssName.FormSelect, FlexCssName.FlexGrow0, SizingCssName.WAuto);
            select.IsShowClientId = true;
            select.NonselectOptionEnable = true;
            select.EnhancePluginEnable = false;

            group.Controls.Add(input = new HtmlInputInt32());
            input.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public int InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlSelect<int> Select
        {
            get => select;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public Int32SelectInput AddOptions(params int[] values)
        {
            foreach(int value in values)
            {
                select.AddOption(value.ToString(), value);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlInputInt32 Input
        {
            get => input;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            select.NonselectOptionText = "指定值";
            select.InitialValue = InitialValue;
            input.InitialValue = InitialValue;

            Script.RegisterAfterJs(new JavascriptBuilder(JS)
                .LeftBracket()
                .JQuery(select)
                .Comma().JQuery(input)
                .CommaString(WebUtil.SELECT_NONSELECT_OPTION_VALUE)
                .RightBracketSemicolon());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out int value)
        {
            if (select.TryGetPostBackValue(out value))
            {
                return true;
            }
            else
            {
                return input.TryGetPostBackValue(out value);
            }
        }
    }
}
