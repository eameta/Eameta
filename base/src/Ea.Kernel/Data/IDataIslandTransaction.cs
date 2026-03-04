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
    public interface IDataIslandTransaction: IDataIsland
    {
        /// <summary>
        /// 底层数据岛
        /// </summary>
        IDataIsland Parent { get; }

        /// <summary>
        /// 是否在本事务中包含
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        bool ContainsInTransaction(DataKey dataKey);

        /// <summary>
        /// 本层是否为空（即无任何变更）
        /// </summary>
        bool IsSelfEmpty { get; }

        /// <summary>
        /// 获取所有发生变化数据
        /// </summary>
        /// <param name="isRecursive"></param>
        /// <returns></returns>
        ICollection<DataIslandData> GetAllChanged(bool isRecursive);

        /// <summary>
        /// 合并到根数据
        /// </summary>
        void MergeToRoot();
    }
}
