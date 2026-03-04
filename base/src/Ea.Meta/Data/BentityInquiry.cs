using System.Collections.Generic;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public static class BentityInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public static List<Edata> List(IRunningContext runningContext, Bentity bentity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(bentity), bentity);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(bentity.EntityName);
            if (bentity.Type == BentityType.Tree)
            {
                criteria.AddOrder(Order.Asc(bentity.Entity.Tree.TreecodeFieldName));
            }
            return Inquiry.List(criteria, null);
        }
    }
}
