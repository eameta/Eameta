using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 分批数据数组基类
    /// </summary>
    /// <typeparam name="TD">数组数据类型</typeparam>
    /// <typeparam name="TK">定位键类型</typeparam>
    public abstract class BatchDataArray<TD, TK>
    {
        private int total;
        private int count;
        private TK next;
        private TD[] items;

        /// <summary>
        /// 
        /// </summary>
        public int Total
        {
            get { return total; }
            set { total = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return count; }
            set { count = value; }
        }

        /// <summary>
        /// 下一批次定位键值
        /// </summary>
        public TK Next
        {
            get { return next; }
            set { next = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual TD[] Items
        {
            get { return items ??= new TD[0]; }
            set { items = value; }
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment
        {
            get;
            set;
        }
    }
}
