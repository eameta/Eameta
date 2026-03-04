using System;
using System.Collections.Generic;
using Ea.Data.Primitive;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(Int64Type))]
    public abstract class AbstractInt64Bfield : AbstractIntegerBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public override object Zero
        {
            get { return 0L; }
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
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Zero), Int64Expression.Zero));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Max), Int64Expression.Max));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Min), Int64Expression.Min));
        }
    }
}