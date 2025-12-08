using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 数据岛服务接口
    /// </summary>
    public interface IDataIslandService
    {
        /// <summary>
        /// 直接创建数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IDataIsland Create(IRunningContext runningContext);

        /// <summary>
        /// 获取数据岛（找不到时抛出异常）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        IDataIsland Get(IRunningContext runningContext, Comb id);

        /// <summary>
        /// 获取数据岛（没有时自动创建）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        IDataIsland EnsureGet(IRunningContext runningContext, Comb id);

        /// <summary>
        /// 尝试获取数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="island"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, Comb id, out IDataIsland island);

        /// <summary>
        /// 保存数据岛
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        void Save(IRunningContext runningContext, IDataIsland dataIsland);
    }
}
