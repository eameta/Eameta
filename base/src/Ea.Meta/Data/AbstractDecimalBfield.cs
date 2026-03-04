using Ea.Data.Primitive;
using Ea.Data.Validating;
using Ea.Expressive;
using System;
using System.Collections.Generic;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(DecimalType))]
    public abstract class AbstractDecimalBfield : AbstractNumericBfield
    {
        string _defaultFormatString;

        /// <summary>
        /// 
        /// </summary>
        public int Precision
        {
            get { return EntityField.DataType.Precision; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Scale
        {
            get { return EntityField.DataType.Scale; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object Zero
        {
            get { return Decimal.Zero; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual string GetFormatString()
        {
            return _defaultFormatString ??= BuildFormatString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string BuildFormatString()
        {
            string scaleFormatString;
            if (Scale > 0)
            {
                scaleFormatString = "." + new String('#', Scale);
            }
            else
            {
                scaleFormatString = String.Empty;
            }

            return "0" + scaleFormatString;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetSampleText(IRunningContext runningContext)
        {
            return Decimal.Zero.ToString(GetFormatString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            if (string.IsNullOrEmpty(formatString))
            {
                return ((decimal)value).ToString(GetFormatString());
            }
            else
            {
                return ((decimal)value).ToString(formatString);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressions"></param>
        protected override void AddCandidateExpressions(IRunningContext runningContext, ICollection<DisplayNamedExpressions> expressions)
        {
            base.AddCandidateExpressions(runningContext, expressions);
            Kernel kernel = runningContext.Kernel;
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Zero), DecimalExpression.Zero));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Max), DecimalExpression.Max));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Min), DecimalExpression.Min));
        }
    }
}