using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class High7Low24
    {
        private readonly byte high;
        private readonly int low;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public High7Low24(int value)
        {
            high = BitConverter.GetBytes((uint) value)[3];
            low = (int) (((uint) value) & 0xFFFFFF);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="high"></param>
        /// <param name="low"></param>
        public High7Low24(int high, int low)
        {
            this.high = BitConverter.GetBytes((uint) high)[0];
            this.low = low;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="high"></param>
        /// <param name="low"></param>
        public High7Low24(byte high, int low)
        {
            this.high = high;
            this.low = low;
        }

        /// <summary>
        /// 
        /// </summary>
        public byte High
        {
            get { return high; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        public High7Low24 OffsetHigh(int offset)
        {
            return new High7Low24(high + offset, low);
        }

        /// <summary>
        /// 
        /// </summary>
        public int Low
        {
            get { return low; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        public High7Low24 OffsetLow(int offset)
        {
            return new High7Low24(high, low + offset);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetValue()
        {
            return (int)((((uint) high) << 24) + (uint) low);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte GetHigh(int value)
        {
            return BitConverter.GetBytes((uint)value)[3];
        }
    }
}
