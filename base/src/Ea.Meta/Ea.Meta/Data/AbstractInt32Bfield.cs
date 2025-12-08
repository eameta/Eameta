using System;
using System.Collections.Generic;
using Ea.Data.Primitive;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Expressive.SystemParameters;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(Int32Type))]
    public abstract class AbstractInt32Bfield : AbstractIntegerBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public override object Zero
        {
            get { return 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void SetInitialValue(Expression value)
        {
            base.SetInitialValue(value);

            if (EntityField != null && value is ParameterExpression parameterExpression)
            {
                if (parameterExpression.Name == MinInt32Parameter.NAME)
                {
                    EntityField.InitialValue = Plain.Serialize(int.MinValue);
                    return;
                }
                else if (parameterExpression.Name == MaxInt32Parameter.NAME)
                {
                    EntityField.InitialValue = Plain.Serialize(int.MaxValue);
                    return;
                }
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
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Zero), Int32Expression.Zero));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Max), Int32Expression.Max));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Min), Int32Expression.Min));
        }
    }
}