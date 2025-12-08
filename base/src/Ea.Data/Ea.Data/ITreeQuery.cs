using System;
using System.Collections.Generic;

namespace Ea.Data
{
    /// <summary>
    /// 树形数据查询接口
    /// </summary>
    public interface ITreeQuery
    {
        /// <summary>
        /// 获取整颗树
        /// </summary>
        /// <returns></returns>
        EdataForest Forest();

        /// <summary>
        /// 获取当前数据的所有上级数据
        /// </summary>
        /// <param name="current"></param>
        /// <param name="includeLob"></param>
        /// <returns></returns>
        List<Edata> GetAncestories(Edata current, bool includeLob);
    }
}