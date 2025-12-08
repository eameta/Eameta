using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 实体表配置器处理器接口
    /// </summary>
    public interface IEntityConfiguratorHandler
    {
        /// <summary>
        /// 加入实体表前调用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        /// <param name="entities"></param>
        /// <param name="enableCache"></param>
        /// <returns>额外增加的实体表</returns>
        IEnumerable<Entity> OnBeforeAdding(IRunningContext runningContext, DataConfigurationSection configurationSection, IEnumerable<Entity> entities, bool enableCache);
    }
}
