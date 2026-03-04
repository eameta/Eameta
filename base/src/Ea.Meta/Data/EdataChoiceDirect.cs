using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EdataChoiceDirect : IEdataChoice
    {
        readonly List<Comb> ids;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="ids"></param>
        public EdataChoiceDirect(string entityName, IEnumerable<Comb> ids)
        {
            EntityName = entityName;
            this.ids = new(ids);
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IList<Comb> GetResult(IRunningContext runningContext)
        {
            return ids.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICriteria GetCriteria(IRunningContext runningContext)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(EntityName);
            Expression expression = new InExpression(entity.IdField.ToExpression(), ValueExpression.CreateAll(ids.ToArray()));
            return runningContext.Actuator<IDao>().CreateCriteria(EntityName).Add(expression);
        }
    }
}
