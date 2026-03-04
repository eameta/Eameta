using Ea.Xml;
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
    [XmlEnumerable(typeof(GroupByColumn), true)]
    public sealed class GroupByColumnCollection: AbstractGroupBySectionCollection<GroupByColumn>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal GroupByColumnCollection(GroupBy parent): base(parent)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data1"></param>
        /// <param name="data2"></param>
        /// <returns></returns>
        public int Compare(Edata data1, Edata data2)
        {
            int count = 0;
            foreach(GroupByColumn column in this)
            {
                if (column.Compare(data1, data2))
                {
                    count++;
                }
                else
                {
                    return count;
                }
            }
            return count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data1"></param>
        /// <param name="data2"></param>
        /// <param name="columnCount"></param>
        /// <returns></returns>
        public bool IsEquals(Edata data1, Edata data2, int columnCount)
        {
            int count = 0;
            foreach (GroupByColumn column in this)
            {
                if (column.Index >= columnCount)
                {
                    break;
                }

                if (column.Compare(data1, data2))
                {
                    count++;
                }
                else
                {
                    return false;
                }
            }
            return count == columnCount;
        }
    }
}
