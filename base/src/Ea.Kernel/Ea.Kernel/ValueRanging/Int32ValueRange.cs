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
    [GuidAttribute("627d6e03-22d1-4cbc-89df-76b5318128d5")] //036e7d62d122bc4c89df76b5318128d5
    public class Int32ValueRange: ValueRange
    {
        private int initial;
        private int min;
        private int max;

        /// <summary>
        /// 初始值
        /// </summary>
        public int Initial
        {
            get { return initial; }
            set { initial = value; }
        }

        /// <summary>
        /// 最小值
        /// </summary>
        public int Min
        {
            get { return min; }
            set { min = value; }
        }

        /// <summary>
        /// 最大值
        /// </summary>
        public int Max
        {
            get { return max; }
            set { max = value; }
        }
    }
}
