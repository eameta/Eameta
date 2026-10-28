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

using Ea.Data.SqlCommand;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 与数据库驱动配套的数据类型
    /// </summary>
    public sealed class DriverDbType
    {
        private readonly string name;
        private readonly bool isBlob;
        private readonly int length;
        private readonly byte precision;
        private readonly byte scale;

        private string fullName;

        /// <summary>
        /// 与数据库驱动配套的数据类型
        /// </summary>
        /// <param name="name"></param>
        public DriverDbType(string name)
            : this(name, false, 0, 0, 0)
        {
        }

        /// <summary>
        /// 与数据库驱动配套的数据类型
        /// </summary>
        /// <param name="name"></param>
        /// <param name="isBlob"></param>
        public DriverDbType(string name, bool isBlob)
            : this(name, isBlob, 0, 0, 0)
        {
        }

        /// <summary>
        /// 与数据库驱动配套的数据类型
        /// </summary>
        /// <param name="name"></param>
        /// <param name="length"></param>
        public DriverDbType(string name, int length)
            : this(name, false, length, 0, 0)
        {
        }

        /// <summary>
        /// 与数据库驱动配套的数据类型
        /// </summary>
        /// <param name="name"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        public DriverDbType(string name, byte precision, byte scale)
            : this(name, false, 0, precision, scale)
        {
        }

        /// <summary>
        /// 与数据库驱动配套的数据类型
        /// </summary>
        /// <param name="name"></param>
        /// <param name="isBlob"></param>
        /// <param name="length"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        public DriverDbType(string name, bool isBlob, int length, byte precision, byte scale)
        {
            this.name = name;
            this.isBlob = isBlob;
            this.scale = scale;
            this.precision = precision;
            this.length = isBlob ? 0 : length;
        }

        /// <summary>
        /// 类型名称
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 长度
        /// </summary>
        public int Length
        {
            get { return length; }
        }

        /// <summary>
        /// 精度
        /// </summary>
        public byte Precision
        {
            get { return precision; }
        }

        /// <summary>
        /// 小数位
        /// </summary>
        public byte Scale
        {
            get { return scale; }
        }

        /// <summary>
        /// 是否是二进制大对象
        /// </summary>
        /// <returns></returns>
        internal bool IsBlob
        {
            get { return isBlob; }
        }

        /// <summary>
        /// 创建范围内的数据类型
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        internal DriverDbType Create(AbstractDriver driver, DataType dataType)
        {
            if (length > 0)
            {
                return new DriverDbType(name, driver.GetCharacterDbTypeLength(dataType));
            }
            if (precision > 0)
            {
                return new DriverDbType(name, dataType.Precision, dataType.Scale);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if (fullName == null)
            {
                if (length > 0)
                {
                    fullName = string.Concat(name, SqlString.OpenParen, length, SqlString.ClosedParen);
                }
                else if (precision > 0)
                {
                    fullName = string.Concat(name, SqlString.OpenParen, precision, SqlString.Comma, scale, SqlString.ClosedParen);
                }
                else
                {
                    fullName = name;
                }
            }
            return fullName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            if (length > 0)
            {
                return name.GetHashCode() ^ length.GetHashCode();
            }
            if (precision > 0)
            {
                return name.GetHashCode() ^ precision.GetHashCode() ^ scale.GetHashCode();
            }
            return name.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (ReferenceEquals(null, obj))
            {
                return false;
            }

            DriverDbType dbType = obj as DriverDbType;
            if (ReferenceEquals(null, dbType))
            {
                return false;
            }

            return name == dbType.name
                     && length == dbType.length
                     && precision == dbType.precision
                     && scale == dbType.scale;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator ==(DriverDbType left, DriverDbType right)
        {
            return Equals(left, right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator !=(DriverDbType left, DriverDbType right)
        {
            return !Equals(left, right);
        }
    }
}