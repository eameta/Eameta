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
using System.Text;

namespace Ea.Serialization
{
    /// <summary>
    /// 
    /// </summary>
    public static class SimpleSerialization
    {
        private static readonly byte[] EMPTY_BYTES = new byte[0];

        private static readonly Type typeofBoolean;
        private static readonly Type typeofBooleanArray;
        private static readonly Type typeofByte;
        private static readonly Type typeofByteArray;
        private static readonly Type typeofChar;
        private static readonly Type typeofCharArray;
        private static readonly Type typeofDateTime;
        private static readonly Type typeofDateTimeArray;
        private static readonly Type typeofDecimal;
        private static readonly Type typeofDecimalArray;
        private static readonly Type typeofDouble;
        private static readonly Type typeofDoubleArray;
        private static readonly Type typeofComb;
        private static readonly Type typeofInt16;
        private static readonly Type typeofInt16Array;
        private static readonly Type typeofInt32;
        private static readonly Type typeofInt32Array;
        private static readonly Type typeofInt64;
        private static readonly Type typeofInt64Array;
        private static readonly Type typeofObject;
        private static readonly Type typeofObjectArray;
        private static readonly Type typeofSByte;
        private static readonly Type typeofSByteArray;
        private static readonly Type typeofSingle;
        private static readonly Type typeofSingleArray;
        private static readonly Type typeofString;
        private static readonly Type typeofStringArray;
        private static readonly Type typeofSystemVoid;
        private static readonly Type typeofTimeSpan;
        private static readonly Type typeofTimeSpanArray;
        private static readonly Type typeofTypeArray;
        private static readonly Type typeofUInt16;
        private static readonly Type typeofUInt16Array;
        private static readonly Type typeofUInt32;
        private static readonly Type typeofUInt32Array;
        private static readonly Type typeofUInt64;
        private static readonly Type typeofUInt64Array;

        static SimpleSerialization()
        {
            typeofString = typeof (string);
            typeofBoolean = typeof (bool);
            typeofByte = typeof (byte);
            typeofChar = typeof (char);
            typeofDecimal = typeof (decimal);
            typeofDouble = typeof (double);
            typeofInt16 = typeof (short);
            typeofInt32 = typeof (int);
            typeofInt64 = typeof (long);
            typeofSByte = typeof (sbyte);
            typeofSingle = typeof (float);
            typeofComb = typeof (Comb);
            typeofTimeSpan = typeof (TimeSpan);
            typeofDateTime = typeof (DateTime);
            typeofUInt16 = typeof (ushort);
            typeofUInt32 = typeof (uint);
            typeofUInt64 = typeof (ulong);
            typeofObject = typeof (object);
            typeofSystemVoid = typeof (void);
            typeofTypeArray = typeof (Type[]);
            typeofObjectArray = typeof (object[]);
            typeofStringArray = typeof (string[]);
            typeofBooleanArray = typeof (bool[]);
            typeofByteArray = typeof (byte[]);
            typeofCharArray = typeof (char[]);
            typeofDecimalArray = typeof (decimal[]);
            typeofDoubleArray = typeof (double[]);
            typeofInt16Array = typeof (short[]);
            typeofInt32Array = typeof (int[]);
            typeofInt64Array = typeof (long[]);
            typeofSByteArray = typeof (sbyte[]);
            typeofSingleArray = typeof (float[]);
            typeofTimeSpanArray = typeof (TimeSpan[]);
            typeofDateTimeArray = typeof (DateTime[]);
            typeofUInt16Array = typeof (ushort[]);
            typeofUInt32Array = typeof (uint[]);
            typeofUInt64Array = typeof (ulong[]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] GetBytes(object value)
        {
            if (value == null)
            {
                return EMPTY_BYTES;
            }

            Type type = value.GetType();

            if (type == typeofString)
            {
                return Encoding.Unicode.GetBytes((string) value);
            }
            else if (type == typeofComb)
            {
                return ((Comb) value).ToByteArray();
            }
            else if (type == typeofInt32)
            {
                return BitConverter.GetBytes((int) value);
            }
            else if (type == typeofDecimal)
            {
                return GetDecimalBytes((decimal) value);
            }
            else if (type == typeofBoolean)
            {
                return BitConverter.GetBytes((bool) value);
            }
            else if (type == typeofDateTime)
            {
                return BitConverter.GetBytes(((DateTime) value).Ticks);
            }
            else if (type == typeofDouble)
            {
                return BitConverter.GetBytes((double) value);
            }
            else if (type == typeofSingle)
            {
                return BitConverter.GetBytes((float) value);
            }
            else if (type == typeofTimeSpan)
            {
                return BitConverter.GetBytes(((TimeSpan) value).Ticks);
            }
            else if (type == typeofInt16)
            {
                return BitConverter.GetBytes((short) value);
            }
            else if (type == typeofUInt16)
            {
                return BitConverter.GetBytes((ushort) value);
            }
            else if (type == typeofUInt32)
            {
                return BitConverter.GetBytes((uint) value);
            }
            else if (type == typeofInt64)
            {
                return BitConverter.GetBytes((long) value);
            }
            else if (type == typeofUInt64)
            {
                return BitConverter.GetBytes((ulong) value);
            }
            else if (type == typeofChar)
            {
                return BitConverter.GetBytes((char) value);
            }

            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static byte[] GetDecimalBytes(decimal value)
        {
            int[] intArray = decimal.GetBits(value);
            byte[] results = new byte[16];
            for (int i = 0; i < intArray.Length; i++)
            {
                byte[] buffer = BitConverter.GetBytes(intArray[i]);
                int offset = i*4;
                results[offset] = buffer[0];
                results[offset + 1] = buffer[1];
                results[offset + 2] = buffer[2];
                results[offset + 3] = buffer[3];
            }
            return results;
        }

        /// <summary>
        /// 获取对象数组的字节数组（本方法获取的字节数组不含类型信息，因此无法反序列化）
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        /// <remarks>测试执行速度是标准二进制序列化的14倍</remarks>
        public static byte[] GetBytes(object[] array)
        {
            if (array == null)
            {
                return EMPTY_BYTES;
            }

            byte[] buffer = new byte[array.Length*4];
            int position = 0;
            for (int i = 0; i < array.Length; i++)
            {
                byte[] bytes = GetBytes(array[i]);
                while (position + bytes.Length >= buffer.Length)
                {
                    byte[] newBuffer = new byte[buffer.Length*2];
                    Buffer.BlockCopy(buffer, 0, newBuffer, 0, buffer.Length);
                    buffer = newBuffer;
                }
                Buffer.BlockCopy(bytes, 0, buffer, position, bytes.Length);
                position += bytes.Length;
            }

            byte[] results = new byte[position];
            Buffer.BlockCopy(buffer, 0, results, 0, position);
            return results;
        }
    }
}