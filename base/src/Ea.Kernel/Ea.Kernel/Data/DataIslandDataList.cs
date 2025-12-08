using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 无标识数据列表
    /// </summary>
    public sealed class DataIslandDataList
    {
        private readonly List<DataIslandData> list = new List<DataIslandData>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void Add(DataIslandData data)
        {
            list.Add(data);
        }
    }
}
