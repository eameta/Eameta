using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SiciteRequirement: CiteRequirement<AbstractSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public SiciteRequirement(AbstractSiciteBfield bfield)
            : base(bfield, bfield.EntitySicite.TargetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requireData"></param>
        /// <returns></returns>
        internal override Expression CreateCondition(Edata requireData)
        {
            return VariableExpression.Eq(Bfield.EntitySicite.LocalIdFieldName, requireData.Id);
        }

        /// <summary>
        /// 断开关系
        /// </summary>
        /// <param name="requireData"></param>
        /// <param name="dependantData"></param>
        /// <returns></returns>
        internal override bool Break(Edata requireData, Edata dependantData)
        {
            string idFieldName = Bfield.EntitySicite.LocalIdFieldName;
            if (dependantData.GetComb(idFieldName) == requireData.Id)
            {
                dependantData[idFieldName] = Comb.Empty;
                return true;
            }
            return false;
        }
    }
}
