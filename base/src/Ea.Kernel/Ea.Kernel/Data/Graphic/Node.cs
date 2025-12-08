using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Graphic
{
    /// <summary>
    /// 节点
    /// </summary>
    public sealed class Node<KEY>
    {
        private readonly KEY key;
        private readonly object data;
        private readonly bool isFixed;

        /// <summary>
        /// 节点
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        public Node(KEY key, object data): this(key, data, false)
        {
        }

        /// <summary>
        /// 节点
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="isFixed"></param>
        public Node( KEY key, object data, bool isFixed )
        {
            this.key = key;
            this.data = data;
            this.isFixed = isFixed;
        }

        /// <summary>
        /// 标识
        /// </summary>
        public KEY Key
        {
            get { return key; }
        }

        /// <summary>
        /// 数据
        /// </summary>
        public object Data
        {
            get { return data; }
        }

        /// <summary>
        /// 是否固定（即在计算独立节点时将本节点视为非独立节点）
        /// </summary>
        public bool IsFixed
        {
            get { return isFixed; }
        }
    }
}
