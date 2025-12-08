using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class Debug
    {
        /// <summary>
        /// 断言，不符合断言时发出信号连接调试器
        /// </summary>
        /// <param name="value"></param>
        public static void Assert(bool value)
        {
#if DEBUG
            if (!value)
            {
                Debugger.Break();
            }
#endif
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void AssertIsFalse(bool value)
        {
#if DEBUG
            if (value)
            {
                Debugger.Break();
            }
#endif
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void AssertIsNull(object value)
        {
#if DEBUG
            if (value != null)
            {
                Debugger.Break();
            }
#endif
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void AssertIsNotNull(object value)
        {
#if DEBUG
            if (value == null)
            {
                Debugger.Break();
            }
#endif
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void AssertIsNotEmpty(Comb value)
        {
#if DEBUG
            if (value == Comb.Empty)
            {
                Debugger.Break();
            }
#endif
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void AssertIsNotEmpty(string value)
        {
#if DEBUG
            if (string.IsNullOrEmpty(value))
            {
                Debugger.Break();
            }
#endif
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void AssertIsNotEmpty(DataKey value)
        {
#if DEBUG
            if (value.IsEmpty)
            {
                Debugger.Break();
            }
#endif
        }
    }
}
