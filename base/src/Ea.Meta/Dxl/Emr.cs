using Ea.Data;
using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Dxl
{
    /// <summary>
    /// API变更结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1c977603-ffec-40f4-a971-be21cc0ad445")] //0376971cecfff440a971be21cc0ad445
    public sealed class Emr
    {
        /// <summary>
        /// 数据标识
        /// </summary>
        public Comb DataId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Emrs Follows
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public DataItemResource CreateDataItemResource(string key, Bentity bentity)
        {
            return DataItemResource.Create<Edata>(false, Comb.Empty, key).AddSpecs(bentity.ToSpecs());
        }
    }
}
