using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Org.BouncyCastle.Asn1.X509.Qualified;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ParameterRelationalExpressionRightShortcutSelect : AbstractExpressionShortcutSelect
    {
        /// <summary>
        /// 
        /// </summary>
        public Type DataType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        protected override void AddDirects(ICollection<UsualExpression> expressions)
        {
            base.AddDirects(expressions);

            if (DataType != null)
            {
                if (DataType == typeof(bool))
                {
                    expressions.Add(new UsualExpression(BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.TrueFalse, true), TrueExpression.Instance));
                    expressions.Add(new UsualExpression(BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.TrueFalse, false), FalseExpression.Instance));
                }
            }
        }
    }
}
