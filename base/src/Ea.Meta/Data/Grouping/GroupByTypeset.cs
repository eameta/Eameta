using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class GroupByTypeset
    {
        readonly int[] rowspans;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnCount"></param>
        public GroupByTypeset(int columnCount)
        {
            rowspans = new int[columnCount];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void Add(int index)
        {
            rowspans[index] = rowspans[index] + 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public int GetRowspan(int index)
        {
            return rowspans[index];
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsTotal
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsSubtotal
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int SubtotalColumnIndex
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnIndex"></param>
        public void SetSubtotal(int columnIndex)
        {
            IsSubtotal = true;
            SubtotalColumnIndex = columnIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupBy"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static GroupByTypeset Ensure(GroupBy groupBy, Edata data)
        {
            GroupByTypeset typeset;
            if (!data.TryGetItem(typeof(GroupByTypeset).FullName, out typeset))
            {
                data.Items.Add(typeof(GroupByTypeset).FullName, typeset = new GroupByTypeset(groupBy.Columns.Count));
            }
            return typeset;
        }
    }
}
