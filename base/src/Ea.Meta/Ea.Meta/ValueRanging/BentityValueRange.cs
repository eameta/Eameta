using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("25816e03-56a0-4647-8829-15cd9cde6b9f")] //036e8125a0564746882915cd9cde6b9f
    public sealed class BentityValueRange: ValueRange
    {
        /// <summary>
        /// 初始值
        /// </summary>
        public string Initial
        {
            get;
            set;
        }

        /// <summary>
        /// 可选类型获取器类型，实现<see cref="IBentityValueRangeBentityGetter"/>。
        /// </summary>
        public Type GetterType
        {
            get;
            set;
        }
    }
}
