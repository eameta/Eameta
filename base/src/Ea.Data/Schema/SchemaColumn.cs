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
using System.Diagnostics;
using Ea.Data.Driver;
using Ea.Data.SqlCommand;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 
    /// </summary>
    [DebuggerDisplay("Name={name}, DriverDbType={DriverDbType}, IsNullable={IsNullable}")]
    public sealed class SchemaColumn
    {
        private readonly string name;

        private readonly DataType dataType;
        private readonly DriverDbType driverDbType;

        internal int UniqueInteger;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="field"></param>
        public SchemaColumn(AbstractDriver driver, EntityField field)
        {
            name = field.Name;
            dataType = field.DataType;
            driverDbType = driver.DbTypeRegistry.GetDriverDbType(driver, field.DataType);
            IsNullable = field.Nullable;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="name"></param>
        /// <param name="driverDbType"></param>
        public SchemaColumn(AbstractDriver driver, string name, DriverDbType driverDbType)
        {
            ArgumentValidation.CheckNull(nameof(driver), driver);
            ArgumentValidation.CheckNull(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(driverDbType), driverDbType);

            this.name = name[0] == '`' ? name.Substring(1, name.Length - 2) : name;
            this.driverDbType = driverDbType;
            try
            {
                dataType = driver.DbTypeRegistry.GetDataType(driver, driverDbType);
            }
            catch(Exception ex)
            {
                throw new EaException(String.Format("Fail to build \"{0}\" column in {1}.", name, driver.DatabaseType), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="driverDbType"></param>
        /// <param name="dataType"></param>
        private SchemaColumn(string name, DriverDbType driverDbType, DataType dataType)
        {
            this.name = name;
            this.driverDbType = driverDbType;
            this.dataType = dataType;
        }

        /// <summary>
        /// 获取列名称
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataType DataType
        {
            get { return dataType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DriverDbType DriverDbType
        {
            get { return driverDbType; }
        }

        /// <summary>
        /// 字段是否允许为空
        /// </summary>
        public bool IsNullable
        {
            get;
            set;
        }

        /// <summary>
        /// 获取别名
        /// </summary>
        /// <param name="database"></param>
        /// <returns></returns>
        public string Alias(AbstractDriver database)
        {
            if (name[0] == SqlString.SingleQuote || char.IsDigit(name, 0))
            {
                return "y" + UniqueInteger + SqlString.Underscore;
            }

            return name;
        }

        /// <summary>
        /// 判断字段是否允许为空
        /// </summary>
        /// <param name="driver"></param>
        /// <returns></returns>
        public bool CheckNullable(AbstractDriver driver)
        {
            return IsNullable || IsBlob;
        }

        /// <summary>
        /// 是否是二进制大对象数据
        /// </summary>
        /// <returns></returns>
        public bool IsBlob
        {
            get { return driverDbType.IsBlob; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return String.Concat(name, SqlString.WHITESPACE, driverDbType);
        }

        /// <summary>
        /// 当前列的数据是否可以无损写入目标列
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="targetColumn"></param>
        /// <returns></returns>
        public bool IsLosslessTo(AbstractDriver driver, SchemaColumn targetColumn)
        {
            return driver.IsLossless(DriverDbType, targetColumn.DriverDbType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return name.GetHashCode() ^ driverDbType.GetHashCode();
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

            if (!(obj is SchemaColumn column))
            {
                return false;
            }

            return name == column.name && driverDbType == column.driverDbType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator ==(SchemaColumn left, SchemaColumn right)
        {
            return Equals(left, right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator !=(SchemaColumn left, SchemaColumn right)
        {
            return !Equals(left, right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SchemaColumn Clone()
        {
            SchemaColumn clone = new SchemaColumn(name, driverDbType, dataType);
            clone.IsNullable = IsNullable;
            clone.UniqueInteger = UniqueInteger;
            return clone;
        }
    }
}