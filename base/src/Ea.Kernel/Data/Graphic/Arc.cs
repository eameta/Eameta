using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Graphic
{
    /// <summary>
    /// 连接弧
    /// </summary>
    /// <typeparam name="NKey">节点标识类型</typeparam>
    public sealed class Arc<NKey>
    {
        private NKey from;
        private NKey to;

        /// <summary>
        /// 连接弧
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        public Arc( NKey from, NKey to )
        {
            this.from = from;
            this.to = to;
        }

        /// <summary>
        /// 起始节点（或依赖者）
        /// </summary>
        public NKey From
        {
            get { return from; }
        }

        /// <summary>
        /// 结束节点（或被依赖者）
        /// </summary>
        public NKey To
        {
            get { return to; }
        }
    }
}
