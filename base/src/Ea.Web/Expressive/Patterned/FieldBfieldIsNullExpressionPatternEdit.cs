using System;
using System.Collections.Generic;
using System.Text;
using Ea.Authorization;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.Data;
using Ea.Web.Expressive;
using Ea.Web.UI;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;
using Ea.Data;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(FieldBfieldIsNullExpressionPattern))]
    sealed class FieldBfieldIsNullExpressionPatternEdit : AbstractExpressionPatternEdit<FieldBfieldIsNullExpressionPattern>
    {
        private HtmlDiv view;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();
            view.SetHtmlContent(Expression.GetDisplayHtml(RunningContext, EditExpressionResource));
        }

        /// <summary>
        /// 
        /// </summary>
        protected override object[] FormCssNames
        {
            get { return new object[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateFormControls(ControlCollection container)
        {
            HtmlDiv formInline = new HtmlDiv();
            formInline.AddCss(LayoutCssName.Row, FlexCssName.AlignItemsCenter, LayoutCssName.G2).AppendTo(container);

            view = new HtmlDiv()
                .AppendTo<HtmlDiv>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            view.AddCss(FormCssName.FormControl, FormCssName.FormControlPlainText);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            expression = null;
            return false;
        }
    }
}
