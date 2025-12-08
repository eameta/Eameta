using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class IntCiteRequirement: CiteRequirement<IntCiteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public IntCiteRequirement(IntCiteBfield bfield)
            : base(bfield, bfield.EntityIntCite.TargetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requireData"></param>
        /// <returns></returns>
        internal override Expression CreateCondition(Edata requireData)
        {
            return VariableExpression.Eq(Bfield.EntityIntCite.LocalIdFieldName, requireData.IntId);
        }

        /// <summary>
        /// 断开关系
        /// </summary>
        /// <param name="requireData"></param>
        /// <param name="dependantData"></param>
        /// <returns></returns>
        internal override bool Break(Edata requireData, Edata dependantData)
        {
            string idFieldName = Bfield.EntityIntCite.LocalIdFieldName;
            if (dependantData.GetInt32(idFieldName) == requireData.IntId)
            {
                dependantData[idFieldName] = Entity.EMPTY_INT_CITE;
                return true;
            }
            return false;
        }

    }
}
