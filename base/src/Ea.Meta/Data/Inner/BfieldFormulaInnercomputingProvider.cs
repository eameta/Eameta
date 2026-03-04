using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BfieldFormulaInnercomputingProvider : AbstractInnercomputingProvider
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intercomputings"></param>
        protected override void AddAll(IRunningContext runningContext, ICollection<IInnercomputing> intercomputings)
        {
            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                if (bentity.Entity.IsView)
                {
                    continue;
                }

                foreach (Bfield bfield in bentity.Fields)
                {
                    AbstractNativeBfield nativeBfield = bfield as AbstractNativeBfield;
                    if (nativeBfield == null || nativeBfield.Formula == null || nativeBfield.Formula.IsEmpty)
                    {
                        continue;
                    }

                    try
                    {
                        JoinFieldBits joinFieldBits = nativeBfield.Formula.GetDependentFields(runningContext);
                        // 仅关注本表字段
                        intercomputings.Add(new BfieldFormulaInnercomputing(nativeBfield.Formula, joinFieldBits.EnsureRoot()));
                    }
                    catch(Exception ex)
                    {
                        Logger.Error(bentity, $"Bentity's formula error: {bfield.GetFullName()}.", ex);
                    }
                }
            }
        }
    }
}
