// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
