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
    [XmlEnumerable(typeof(GroupByValue), true)]
    public sealed class GroupByValueCollection: AbstractGroupBySectionCollection<GroupByValue>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal GroupByValueCollection(GroupBy parent): base(parent)
        {
        }
    }
}
