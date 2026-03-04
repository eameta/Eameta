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
    internal sealed class EntityConfiguratorHandler : IEntityConfiguratorHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        /// <param name="entities"></param>
        /// <param name="enableCache"></param>
        /// <returns></returns>
        public IEnumerable<Entity> OnBeforeAdding(IRunningContext runningContext, DataConfigurationSection configurationSection, IEnumerable<Entity> entities, bool enableCache)
        {
            List<Entity> results = new List<Entity>();

            foreach (Entity entity in entities)
            {
                if (entity.Tree != null && entity.Tree.GetSpread())
                {
                    results.Add(entity.Tree.CreateSpread());
                }
            }

            return results;
        }
    }
}
