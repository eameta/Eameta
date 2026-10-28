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

using Ea.Expressive;
using Ea.Security;
using Ea.UI;
using Ea.Xml;
using ProtoBuf;
using System;
using System.Security.Cryptography;

namespace Ea
{
    /// <summary>
    /// COMB生成器（改良的Guid，封装Guid，方便后期扩展功能）
    /// </summary>
    /// <remarks>
    /// 设计思路和代码来源：
    /// The Cost of GUIDs as Primary Keys
    /// Jimmy Nilsson
    /// http://www.informit.com/articles/article.asp?p=25862 seqNum=1
    /// 结合其它数据库中Guid类型的存储和排序，将日期时间字段放在前八个字节。
    /// |     8字节时间戳      |         8字节随机位     |
    /// 0  1  2  3  4  5  6  7  8  9  10 11 12 13 14 15
    /// -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- 
    /// 开头8位从 00 00 00 00 00 00 00 00 到 2b ca 28 75 f4 37 3f ff，即给定时间的ticks数
    /// 6E2DD870-BC5A-41E4-8514-AC6A011BE42D
    /// 371BB67E-1CD9-40AF-8529-AC6A011BE42D
    /// 3B664875-99A6-44DC-87AA-AC6A011BE42D
    /// DB49AFE9-2409-497E-A271-AC6A011BE42D
    /// A67120D4-EE58-4DC7-AC1B-AC6A011BE42D
    /// 2AE6F9FA-414A-477E-B6F0-AC6A011BE42D
    /// 0DDFEC5F-FB71-49B7-BD22-AC6A011BE42D
    /// </remarks>
    [ProtoContract]
    public readonly struct Comb: IComparable, IComparable<Comb>, IEquatable<Comb>, IXmlIgnoreDynamic
    {
        private static readonly char[] HexChars = "0123456789abcdef".ToCharArray();

        [ProtoMember(1)]
        private readonly Guid guid;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        private Comb(Guid guid)
        {
            this.guid = guid;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get { return guid == Guid.Empty; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static bool operator ==(Comb a, Comb b)
        {
            return a.guid == b.guid;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static bool operator !=(Comb a, Comb b)
        {
            return a.guid != b.guid;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override readonly bool Equals(object obj)
        {
            return obj is Comb comb && Equals(comb);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Equals(Comb value)
        {
            return guid.Equals(value.guid);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override readonly int GetHashCode()
        {
            return guid.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override readonly string ToString()
        {
            byte[] bytes = guid.ToByteArray();
            char[] chars = new char[bytes.Length * 2];
            for (int i = 0; i < 16; i++)
            {
                byte b = bytes[i];
                chars[i * 2] = HexChars[b >> 4];
                chars[i * 2 + 1] = HexChars[b & 0x0F];
            }
            return new string(chars);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public readonly int CompareTo(object value)
        {
            if (value == null)
            {
                return 1;
            }
            return CompareTo((Comb)value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public readonly int CompareTo(Comb value)
        {
            Span<byte> bytes1 = stackalloc byte[16];
            Span<byte> bytes2 = stackalloc byte[16];

            // .NET Standard 2.1+ / .NET 6 支持
            guid.TryWriteBytes(bytes1);
            value.guid.TryWriteBytes(bytes2);

            // 手动字典序比较（无分支预测友好写法）
            for (int i = 0; i < 16; i++)
            {
                byte b1 = bytes1[i];
                byte b2 = bytes2[i];
                if (b1 != b2)
                    return b1 < b2 ? -1 : 1;
            }
            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public readonly Comb ChangeDateTime(DateTime dateTime)
        {
            return new Comb(ReplaceDateTimeImpl(guid, dateTime.ToUniversalTime()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public readonly DateTime GetUtcDateTime()
        {
            return GetDateTimeImpl(guid.ToByteArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public readonly DateTime GetLocalDateTime()
        {
            return GetDateTimeImpl(guid.ToByteArray()).ToLocalTime();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public readonly DateTimeOffset GetDateTimeOffset()
        {
            return new DateTimeOffset(GetDateTimeImpl(guid.ToByteArray()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public readonly byte[] ToByteArray()
        {
            return guid.ToByteArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="startIndex"></param>
        /// <returns></returns>
        public static Comb FromByteArray(byte[] bytes, int startIndex = 0)
        {
            ArgumentValidation.CheckNull(nameof(bytes), bytes);
            ArgumentValidation.CheckRange(nameof(startIndex), startIndex, 0, bytes.Length);
            ArgumentValidation.CheckRange(nameof(bytes.Length), bytes.Length, startIndex + 16, int.MaxValue);
            return new Comb(new Guid(bytes.AsSpan(startIndex, 16)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public readonly Guid ToGuid()
        {
            return guid;
        }

        /// <summary>
        /// 异或计算，保留当前的时间戳部分
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public readonly Comb Xor(Comb target)
        {
            byte[] bytes1 = ToByteArray();
            byte[] bytes2 = target.ToByteArray();

            for (int i = 8; i < 16; i++)
            {
                bytes1[i] = (byte)(bytes1[i] ^ bytes2[i]);
            }
            return NewComb(bytes1);
        }

        /// <summary>
        /// 异或计算，用传入的目标计算出Comb来进行异或，保留当前的时间戳部分
        /// </summary>
        /// <param name="targets"></param>
        /// <returns></returns>
        public readonly Comb Xor(params object[] targets)
        {
            return Xor(Comb.NewComb(targets));
        }

        /// <summary>
        /// 
        /// </summary>
        readonly bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        public static readonly Comb Empty = new Comb(Guid.Empty);

        /// <summary>
        /// 
        /// </summary>
        public static readonly string EmptyString = Empty.ToString();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static Comb Parse(string input)
        {
            if (input == null || input.Length != 32)
            {
                throw new ArgumentException("input format error.", nameof(input));
            }
            return new Comb(new Guid(Formatter.HexToBytes(input)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <param name="comb"></param>
        /// <returns></returns>
        public static bool TryParse(string input, out Comb comb)
        {
            if (input == null || input.Length != 32)
            {
                comb = Empty;
                return false;
            }

            try
            {
                comb = new Comb(new Guid(Formatter.HexToBytes(input)));
                return true;
            }
            catch
            {
                comb = Empty;
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static Comb NewComb()
        {
            return NewComb(DateTimeUtil.PreciseNowUtc());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static Comb NewComb(DateTime dateTime)
        {
            Guid guid = ReplaceDateTimeImpl(dateTime.ToUniversalTime());
            return new Comb(guid);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        public static Comb NewComb(Guid guid)
        {
            return new Comb(guid);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static Comb NewComb(byte[] bytes)
        {
            ArgumentValidation.CheckNull(nameof(bytes), bytes);
            ArgumentValidation.CheckRange(nameof(bytes.Length), bytes.Length, 16, 16);
            return new Comb(new Guid(bytes));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Comb NewComb(string text)
        {
            return Parse(text);
        }
        
        /// <summary>
        /// 内容计算Hash
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static Comb NewComb(params object[] args)
        {
            // 以换行符分隔
            const byte SPLIT = 10;
            // 以退格符作为空引用，这样可以解决空引用的问题
            const byte NULL = 8;

            Hasher hasher = new Hasher(HashType.Md5);
            bool first = true;
            if (args != null)
            {
                foreach (object arg in args)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        hasher.Write(SPLIT);
                    }

                    if (arg == null)
                    {
                        hasher.Write(NULL);
                    }
                    else
                    {
                        hasher.Write(Util.GetBytes(arg));
                    }
                }
            }

            hasher.End();

            byte[] bytes = hasher.GetHash();
            ReplaceDateTimeImpl(bytes, DateTime.UtcNow);
            return new Comb(new Guid(bytes));
        }

        #region 工具方法 - 处理时间部分

        /// <summary>
        /// 根据给定日期时间生成GUID，后8位取随机
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        private static Guid ReplaceDateTimeImpl(DateTime dateTime)
        {
            byte[] guidArray = new byte[16];
            RandomNumberGenerator.Fill(guidArray.AsSpan(8));
            ReplaceDateTimeImpl(guidArray, dateTime);
            return new Guid(guidArray);
        }

        /// <summary>
        /// 设置GUID的时间信息，并返回设置后的GUID
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        private static Guid ReplaceDateTimeImpl(Guid guid, DateTime dateTime)
        {
            byte[] guidArray = guid.ToByteArray();
            ReplaceDateTimeImpl(guidArray, dateTime);
            return new Guid(guidArray);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="dateTime"></param>
        private static void ReplaceDateTimeImpl(byte[] bytes, DateTime dateTime)
        {
            long ticks = dateTime.Ticks;
            byte[] ticksArray = BitConverter.GetBytes(ticks);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(ticksArray);
            }
            Array.Copy(ticksArray, 0, bytes, 0, 8);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        private static DateTime GetDateTimeImpl(byte[] bytes)
        {
            byte[] ticksArray = new byte[8];
            Array.Copy(bytes, 0, ticksArray, 0, 8);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(ticksArray);
            }

            // 获得Tick数 
            long ticks = BitConverter.ToInt64(ticksArray, 0);

            if (ticks >= DateTime.MaxValue.Ticks)
            {
                return DateTime.MaxValue;
            }
            if (ticks <= DateTime.MinValue.Ticks)
            {
                return DateTime.MinValue;
            }
            return new DateTime(ticks, DateTimeKind.Utc);
        }

        #endregion

        /// <summary>
        /// 指定Guid值是否可以转换为有效的Comb值
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        internal static bool IsValid(Guid guid)
        {
            byte[] ticksArray = new byte[8];
            Array.Copy(guid.ToByteArray(), 0, ticksArray, 0, 8);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(ticksArray);
            }

            // 获得毫秒数 
            long ticks = BitConverter.ToInt64(ticksArray, 0);
            return ticks >= DateTime.MinValue.Ticks && ticks <= DateTime.MaxValue.Ticks;
        }
    }
}