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
using System.Text;

namespace Ea.Emit
{
    /// <summary>
    /// 
    /// </summary>
    internal static class ArithmeticHelper
    {
        #region 加法

        // double
        public static object Add(double operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, ulong operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(double operand1, decimal operand2)
        {
            throw new NotSupportedException();
        }

        // float
        public static object Add(float operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, ulong operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(float operand1, decimal operand2)
        {
            throw new NotSupportedException();
        }

        // decimal
        public static object Add(decimal operand1, double operand2)
        {
            throw new NotSupportedException();
        }
        public static object Add(decimal operand1, float operand2)
        {
            throw new NotSupportedException();
        }
        public static object Add(decimal operand1, decimal operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(decimal operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(decimal operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(decimal operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(decimal operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(decimal operand1, ulong operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(decimal operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(decimal operand1, byte operand2)
        {
            return operand1 + operand2;
        }

        // int
        public static object Add(int operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(int operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(int operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(int operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(int operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(int operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(int operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 + operand2;
        }
        public static object Add(int operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(int operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(int operand1, decimal operand2)
        {
            return operand1 + operand2;
        }

        // long
        public static object Add(long operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(long operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(long operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(long operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(long operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(long operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(long operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 + operand2;
        }
        public static object Add(long operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(long operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(long operand1, decimal operand2)
        {
            return operand1 + operand2;
        }

        // short
        public static object Add(short operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(short operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(short operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(short operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(short operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(short operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(short operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 + operand2;
        }
        public static object Add(short operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(short operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(short operand1, decimal operand2)
        {
            return operand1 + operand2;
        }

        // uint
        public static object Add(uint operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, ulong operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(uint operand1, decimal operand2)
        {
            return operand1 + operand2;
        }

        // ulong
        public static object Add(ulong operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ulong operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ulong operand1, int operand2)
        {
            throw new NotSupportedException();
            //return operand1 + operand2;
        }
        public static object Add(ulong operand1, long operand2)
        {
            throw new NotSupportedException();
            //return operand1 + operand2;
        }
        public static object Add(ulong operand1, short operand2)
        {
            throw new NotSupportedException();
            //return operand1 + operand2;
        }
        public static object Add(ulong operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ulong operand1, ulong operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ulong operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ulong operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ulong operand1, decimal operand2)
        {
            return operand1 + operand2;
        }

        // ushort
        public static object Add(ushort operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, ulong operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(ushort operand1, decimal operand2)
        {
            return operand1 + operand2;
        }

        // byte
        public static object Add(byte operand1, double operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, float operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, int operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, long operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, short operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, uint operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, ulong operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, ushort operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, byte operand2)
        {
            return operand1 + operand2;
        }
        public static object Add(byte operand1, decimal operand2)
        {
            return operand1 + operand2;
        }

        #endregion

        #region 减法

        // decimal
        public static object Subtract(decimal operand1, decimal operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(decimal operand1, double operand2)
        {
            throw new NotSupportedException();
        }
        public static object Subtract(decimal operand1, float operand2)
        {
            throw new NotSupportedException();
        }
        public static object Subtract(decimal operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(decimal operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(decimal operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(decimal operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(decimal operand1, ulong operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(decimal operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(decimal operand1, byte operand2)
        {
            return operand1 - operand2;
        }

        // double
        public static object Subtract(double operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, ulong operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(double operand1, decimal operand2)
        {
            throw new NotSupportedException();
        }

        // float
        public static object Subtract(float operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, ulong operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(float operand1, decimal operand2)
        {
            throw new NotSupportedException();
        }

        // int
        public static object Subtract(int operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(int operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(int operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(int operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(int operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(int operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(int operand1, ulong operand2)
        {
            throw new NotSupportedException();
        }
        public static object Subtract(int operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(int operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(int operand1, decimal operand2)
        {
            return operand1 - operand2;
        }

        // long
        public static object Subtract(long operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(long operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(long operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(long operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(long operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(long operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(long operand1, ulong operand2)
        {
            throw new NotSupportedException();
        }
        public static object Subtract(long operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(long operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(long operand1, decimal operand2)
        {
            return operand1 - operand2;
        }

        // short
        public static object Subtract(short operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(short operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(short operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(short operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(short operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(short operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(short operand1, ulong operand2)
        {
            throw new NotSupportedException();
        }
        public static object Subtract(short operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(short operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(short operand1, decimal operand2)
        {
            return operand1 - operand2;
        }

        // uint
        public static object Subtract(uint operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, ulong operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(uint operand1, decimal operand2)
        {
            return operand1 - operand2;
        }

        // ulong
        public static object Subtract(ulong operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, int operand2)
        {
            throw new NotSupportedException();
            //return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, long operand2)
        {
            throw new NotSupportedException();
            //return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, short operand2)
        {
            throw new NotSupportedException();
            //return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, ulong operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ulong operand1, decimal operand2)
        {
            return operand1 - operand2;
        }

        // ushort
        public static object Subtract(ushort operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, ulong operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(ushort operand1, decimal operand2)
        {
            return operand1 - operand2;
        }

        // byte
        public static object Subtract(byte operand1, double operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, float operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, int operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, long operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, short operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, uint operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, ulong operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, ushort operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, byte operand2)
        {
            return operand1 - operand2;
        }
        public static object Subtract(byte operand1, decimal operand2)
        {
            return operand1 - operand2;
        }

        #endregion

        #region 乘法

        // decimal
        public static object Multiply(decimal operand1, double operand2)
        {
            throw new NotSupportedException();
        }
        public static object Multiply(decimal operand1, float operand2)
        {
            throw new NotSupportedException();
        }
        public static object Multiply(decimal operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(decimal operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(decimal operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(decimal operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(decimal operand1, ulong operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(decimal operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(decimal operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(decimal operand1, decimal operand2)
        {
            return operand1 * operand2;
        }

        // double
        public static object Multiply(double operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, ulong operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(double operand1, decimal operand2)
        {
            throw new NotSupportedException();
        }

        // float
        public static object Multiply(float operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, ulong operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(float operand1, decimal operand2)
        {
            throw new NotSupportedException();
        }

        // int
        public static object Multiply(int operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(int operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(int operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(int operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(int operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(int operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(int operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 * operand2;
        }
        public static object Multiply(int operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(int operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(int operand1, decimal operand2)
        {
            return operand1 * operand2;
        }

        // long
        public static object Multiply(long operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(long operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(long operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(long operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(long operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(long operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(long operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 * operand2;
        }
        public static object Multiply(long operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(long operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(long operand1, decimal operand2)
        {
            return operand1 * operand2;
        }

        // short
        public static object Multiply(short operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(short operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(short operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(short operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(short operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(short operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(short operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 * operand2;
        }
        public static object Multiply(short operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(short operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(short operand1, decimal operand2)
        {
            return operand1 * operand2;
        }

        // uint
        public static object Multiply(uint operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, ulong operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(uint operand1, decimal operand2)
        {
            return operand1 * operand2;
        }

        // ulong
        public static object Multiply(ulong operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, int operand2)
        {
            throw new NotSupportedException();
            //return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, long operand2)
        {
            throw new NotSupportedException();
            //return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, short operand2)
        {
            throw new NotSupportedException();
            //return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, ulong operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ulong operand1, decimal operand2)
        {
            return operand1 * operand2;
        }

        // ushort
        public static object Multiply(ushort operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, ulong operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(ushort operand1, decimal operand2)
        {
            return operand1 * operand2;
        }

        // byte
        public static object Multiply(byte operand1, double operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, float operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, int operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, long operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, short operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, uint operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, ulong operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, ushort operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, byte operand2)
        {
            return operand1 * operand2;
        }
        public static object Multiply(byte operand1, decimal operand2)
        {
            return operand1 * operand2;
        }

        #endregion

        #region 除法

        // decimal
        public static object Divide(decimal operand1, double operand2)
        {
            throw new NotSupportedException();
        }
        public static object Divide(decimal operand1, float operand2)
        {
            throw new NotSupportedException();
        }
        public static object Divide(decimal operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(decimal operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(decimal operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(decimal operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(decimal operand1, ulong operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(decimal operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(decimal operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(decimal operand1, decimal operand2)
        {
            return operand1 / operand2;
        }

        // double
        public static object Divide(double operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, ulong operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(double operand1, decimal operand2)
        {
            throw new NotSupportedException();
        }

        // float
        public static object Divide(float operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, ulong operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(float operand1, decimal operand2)
        {
            throw new NotSupportedException();
        }

        // int
        public static object Divide(int operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(int operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(int operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(int operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(int operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(int operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(int operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 / operand2;
        }
        public static object Divide(int operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(int operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(int operand1, decimal operand2)
        {
            return operand1 / operand2;
        }

        // long
        public static object Divide(long operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(long operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(long operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(long operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(long operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(long operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(long operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 / operand2;
        }
        public static object Divide(long operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(long operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(long operand1, decimal operand2)
        {
            return operand1 / operand2;
        }

        // short
        public static object Divide(short operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(short operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(short operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(short operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(short operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(short operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(short operand1, ulong operand2)
        {
            throw new NotSupportedException();
            //return operand1 / operand2;
        }
        public static object Divide(short operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(short operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(short operand1, decimal operand2)
        {
            return operand1 / operand2;
        }

        // uint
        public static object Divide(uint operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, ulong operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(uint operand1, decimal operand2)
        {
            return operand1 / operand2;
        }

        // ulong
        public static object Divide(ulong operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ulong operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ulong operand1, int operand2)
        {
            throw new NotSupportedException();
            //return operand1 / operand2;
        }
        public static object Divide(ulong operand1, long operand2)
        {
            throw new NotSupportedException();
            //return operand1 / operand2;
        }
        public static object Divide(ulong operand1, short operand2)
        {
            throw new NotSupportedException();
            //return operand1 / operand2;
        }
        public static object Divide(ulong operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ulong operand1, ulong operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ulong operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ulong operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ulong operand1, decimal operand2)
        {
            return operand1 / operand2;
        }

        // ushort
        public static object Divide(ushort operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, ulong operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(ushort operand1, decimal operand2)
        {
            return operand1 / operand2;
        }

        // byte
        public static object Divide(byte operand1, double operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, float operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, int operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, long operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, short operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, uint operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, ulong operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, ushort operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, byte operand2)
        {
            return operand1 / operand2;
        }
        public static object Divide(byte operand1, decimal operand2)
        {
            return operand1 / operand2;
        }

        #endregion
    }
}
