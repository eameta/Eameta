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

        private static readonly Type typeofComb = typeof (Comb);
        private static readonly Type typeofDateTimeOffset = typeof (DateTimeOffset);
        private static readonly Type typeofTimeSpan = typeof (TimeSpan);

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

            switch (Type.GetTypeCode(type))
            {
                case TypeCode.String:
                    return Encoding.Unicode.GetBytes((string) value);
                case TypeCode.Int32:
                    return BitConverter.GetBytes((int) value);
                case TypeCode.Decimal:
                    return GetDecimalBytes((decimal) value);
                case TypeCode.Boolean:
                    return BitConverter.GetBytes((bool) value);
                case TypeCode.DateTime:
                    return BitConverter.GetBytes(((DateTime) value).Ticks);
                case TypeCode.Double:
                    return BitConverter.GetBytes((double) value);
                case TypeCode.Single:
                    return BitConverter.GetBytes((float) value);
                case TypeCode.Int16:
                    return BitConverter.GetBytes((short) value);
                case TypeCode.UInt16:
                    return BitConverter.GetBytes((ushort) value);
                case TypeCode.UInt32:
                    return BitConverter.GetBytes((uint) value);
                case TypeCode.Int64:
                    return BitConverter.GetBytes((long) value);
                case TypeCode.UInt64:
                    return BitConverter.GetBytes((ulong) value);
                case TypeCode.Char:
                    return BitConverter.GetBytes((char) value);
                case TypeCode.Object:
                    if (type == typeofComb)
                    {
                        return ((Comb) value).ToByteArray();
                    }
                    if (type == typeofDateTimeOffset)
                    {
                        return GetDateTimeOffsetBytes((DateTimeOffset) value);
                    }
                    if (type == typeofTimeSpan)
                    {
                        return BitConverter.GetBytes(((TimeSpan) value).Ticks);
                    }
                    break;
            }

            throw new NotSupportedException($"Unexpected type {type}");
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
        /// 与 BaseTypeUtil 保持一致：UTC刻度（8字节）+ 偏移分钟数（4字节）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static byte[] GetDateTimeOffsetBytes(DateTimeOffset value)
        {
            byte[] results = new byte[12];
            Buffer.BlockCopy(BitConverter.GetBytes(value.UtcTicks), 0, results, 0, 8);
            Buffer.BlockCopy(BitConverter.GetBytes((int) value.Offset.TotalMinutes), 0, results, 8, 4);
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
            if (array == null || array.Length == 0)
            {
                return EMPTY_BYTES;
            }

            byte[] buffer = new byte[array.Length*4];
            int position = 0;
            for (int i = 0; i < array.Length; i++)
            {
                byte[] bytes = GetBytes(array[i]);
                int requiredLength = position + bytes.Length;
                if (requiredLength > buffer.Length)
                {
                    // 一次扩容到足够大（至少翻倍），避免逐次翻倍的重复拷贝
                    byte[] newBuffer = new byte[Math.Max(requiredLength, buffer.Length*2)];
                    Buffer.BlockCopy(buffer, 0, newBuffer, 0, position);
                    buffer = newBuffer;
                }
                Buffer.BlockCopy(bytes, 0, buffer, position, bytes.Length);
                position = requiredLength;
            }

            if (position == buffer.Length)
            {
                return buffer;
            }

            byte[] results = new byte[position];
            Buffer.BlockCopy(buffer, 0, results, 0, position);
            return results;
        }
    }
}
