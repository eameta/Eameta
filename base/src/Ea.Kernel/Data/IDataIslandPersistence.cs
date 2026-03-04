using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 数据岛持久化器接口
    /// </summary>
    public interface IDataIslandPersistence
    {
        /// <summary>
        /// 尝试获取
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="dataIsland"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, Comb id, out IDataIsland dataIsland);

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        void Save(IRunningContext runningContext, IDataIsland dataIsland);
    }
}
