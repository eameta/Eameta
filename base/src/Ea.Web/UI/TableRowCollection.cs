using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class TableRowCollection
    {
        private readonly Dictionary<int, TableRow> indexMap = new Dictionary<int, TableRow>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public TableRow EnsureRow(int index)
        {
            TableRow tr;
            if (!indexMap.TryGetValue(index, out tr))
            {
                indexMap.Add(index, tr = new TableRow());
            }
            return tr;
        }
    }
}
