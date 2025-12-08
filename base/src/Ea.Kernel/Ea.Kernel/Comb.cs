using Ea.Security;
using Ea.UI;
using Ea.Xml;
using ProtoBuf;
using System;
using System.Data;
using System.Globalization;
using System.Linq;

namespace Ea
{
    /// <summary>
    /// COMB（改良的Guid）生成器，
    /// </summary>
    /// <remarks>
    /// 设计思路和代码来源：
    /// The Cost of GUIDs as Primary Keys
    /// Jimmy Nilsson
    /// http://www.informit.com/articles/article.asp?p=25862 seqNum=1
    /// 结合其它数据库中Guid类型的存储和排序，将日期时间字段放在前八个字节（原Comb是放在最后六个字节和倒数第七和第八）。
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
    public struct Comb: IComparable, IComparable<Comb>, IEquatable<Comb>, IXmlIgnoreDynamic
    {
        [ProtoMember(1)]
        private readonly Guid guid;

        private string stringCache;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        private Comb(Guid guid)
        {
            this.guid = guid;
            stringCache = null;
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
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Comb))
            {
                return false;
            }
            return guid.Equals(((Comb)obj).guid);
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
        public override int GetHashCode()
        {
            return guid.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if (stringCache != null)
            {
                return stringCache;
            }

            byte[] bytes = guid.ToByteArray();
            char[] chars = new char[bytes.Length * 2];

            for(int i = 0; i < bytes.Length; i++)
            {
                string byteChars = bytes[i].ToString("x2", CultureInfo.InvariantCulture);
                int position = i * 2;
                chars[position] = byteChars[0];
                chars[position + 1] = byteChars[1];
            }

            return stringCache = new string(chars);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int CompareTo(object value)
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
        public int CompareTo(Comb value)
        {
            byte[] bytes1 = guid.ToByteArray();
            byte[] bytes2 = value.guid.ToByteArray();
            for (int i = 0; i < 16; i++)
            {
                byte byte1 = bytes1[i], byte2 = bytes2[i];
                if (byte1 < byte2)
                {
                    return -1;
                }
                else if (byte1 > byte2)
                {
                    return 1;
                }
            }
            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public Comb ChangeDateTime(DateTime dateTime)
        {
            return new Comb(ReplaceDateTimeImpl(guid, dateTime));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DateTime GetDateTime()
        {
            return GetDateTimeImpl(guid.ToByteArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public byte[] ToByteArray()
        {
            return guid.ToByteArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Guid ToGuid()
        {
            return guid;
        }

        /// <summary>
        /// 异或计算，保留当前的时间戳部分
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public Comb Xor(Comb target)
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
        public Comb Xor(params object[] targets)
        {
            return Xor(Comb.NewComb(targets));
        }

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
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
        /// <returns></returns>
        public static Comb NewComb()
        {
            return NewComb(DateTimeUtil.PreciseNow());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static Comb NewComb(DateTime dateTime)
        {
            Guid guid = ReplaceDateTimeImpl(Guid.NewGuid(), dateTime);
            return new Comb(guid);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        public static Comb NewComb(Guid guid)
        {
            GetDateTimeImpl(guid.ToByteArray());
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
            GetDateTimeImpl(bytes);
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
            ReplaceDateTimeImpl(bytes, DateTime.Now);
            return new Comb(new Guid(bytes));
        }

        #region 工具方法 - 处理时间部分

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
            return new DateTime(ticks);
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