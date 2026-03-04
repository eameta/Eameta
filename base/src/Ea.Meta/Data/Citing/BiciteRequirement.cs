using System;
using Ea.Expressive;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BiciteRequirement : CiteRequirement<AbstractBiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="require"></param>
        public BiciteRequirement(AbstractBiciteBfield bfield, string require)
            : base(bfield, require)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requireData"></param>
        /// <returns></returns>
        internal override Expression CreateCondition(Edata requireData)
        {
            return Expression.And(VariableExpression.Eq(Bfield.EntityBicite.LocalIdFieldName, requireData.Id),
                                         VariableExpression.Eq(Bfield.EntityBicite.LocalTargetFieldName, requireData.EntitySn));
        }

        /// <summary>
        /// 断开关系
        /// </summary>
        /// <param name="requireData"></param>
        /// <param name="dependantData"></param>
        /// <returns></returns>
        internal override bool Break(Edata requireData, Edata dependantData)
        {
            string idFieldName = Bfield.EntityBicite.LocalIdFieldName;
            string targetFieldName = Bfield.EntityBicite.LocalTargetFieldName;
            if (dependantData.GetComb(idFieldName) == requireData.Id
                 && dependantData.GetInt32(targetFieldName) == requireData.EntitySn)
            {
                dependantData[idFieldName] = Comb.Empty;
                dependantData[targetFieldName] = 0;
                return true;
            }
            return false;
        }
    }
}