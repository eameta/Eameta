using System.Collections;

namespace Ea.Data
{
    /// <summary>
    /// 树型数据应实现的接口
    /// </summary>
    public interface ITree
    {
        /// <summary>
        /// 父节点
        /// </summary>
        ITree Parent { get; }

        /// <summary>
        /// 节点在兄弟节点集合中的顺序数（从0开始，如果不存在就为-1）
        /// </summary>
        /// <returns></returns>
        int GetIndex();

        /// <summary>
        /// 子节点集合
        /// </summary>
        ITreeCollection Children { get; }
    }
}