using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8ebc9303-7c16-491e-9647-9df90482d8c4")] //0393bc8e167c1e4996479df90482d8c4
    [Product(typeof(AbstractCombBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemCombBfieldControl : QueryItemBfieldControl
    {
        static readonly Comb Null = Comb.NewComb("0393bc92376d0e4d993a620bf90d4e6c");

        readonly HtmlInputComb input;
        readonly HtmlClientButton emptyBtn;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemCombBfieldControl()
        {
            HtmlDiv inputGroup = new HtmlDiv()
                .AddCss(InputGroupCssName.InputGroup)
                .AppendTo<HtmlDiv>(Body);

            inputGroup.Controls.Add(input = new HtmlInputComb() { EmptyInputEnable = true, EmptyInputValue = Null, InitialValue = Null });
            inputGroup.Controls.Add(emptyBtn = new HtmlClientButton().AddCss(BtnCssName.Btn, BtnCssName.BtnLight).As<HtmlClientButton>());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            input.IsShowClientId = true;
            emptyBtn.SetContent(GetString(UsualText.EmptyValue));
            emptyBtn.AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder().JQuery(input).Append(".val(")
                .String(Comb.Empty.ToString())
                .Append(")").ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            EntityField field = QueryItemBfield.Bfield.As<AbstractCombBfield>().EntityField;

            Expression condition = null;
            Comb value;
            if (input.TryGetPostBackValue(out value) && value != Null)
            {
                condition = new EqExpression(QueryItemBfield.Variables[0], ValueExpression.Create(value));
            }

            return condition;
        }
    }
}
