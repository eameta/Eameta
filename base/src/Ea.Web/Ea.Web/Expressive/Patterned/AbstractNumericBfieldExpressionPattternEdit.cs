using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractNumericBfieldExpressionPattternEdit<TF> : AbstractFieldBfieldExpressionPattternEdit<TF> where TF: AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="operatorSelect"></param>
        protected override void AddOperators(HtmlSelect<RelationalOperator> operatorSelect)
        {
            base.AddOperators(operatorSelect);
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Lt), RelationalOperator.Lt));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Le), RelationalOperator.Le));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Gt), RelationalOperator.Gt));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Ge), RelationalOperator.Ge));
        }
    }
}
