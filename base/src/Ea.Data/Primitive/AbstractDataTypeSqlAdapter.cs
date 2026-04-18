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
using System.Data;
using System.Text;
using Ea.Data.Driver;
using Ea.Data.Properties;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDataTypeSqlAdapter: IDataTypeSqlAdapter
    {
        /// <summary>
        /// 基础数据类型
        /// </summary>
        public abstract Type Type { get; }

        /// <summary>
        /// 空值安全的读取方法，将数据库空值转换为null
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="reader"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public object NullSafeGet(DataType dataType, AbstractDriver driver, IDataReader reader, string name)
        {
            return NullSafeGet(dataType, driver, reader, reader.GetOrdinal(name));
        }

        /// <summary>
        /// 空值安全的读取方法，将数据库空值转换为null
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="reader"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public virtual object NullSafeGet(DataType dataType, AbstractDriver driver, IDataReader reader, int index)
        {
            if (reader.IsDBNull(index))
            {
                return dataType.EmptyValue;
            }

            try
            {
                return ReadValue(dataType, driver, reader, index);
            }
            catch (Exception ex)
            {
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Primitive_AbstractDataTypeSqlAdapter_NullSafeGetFail, GetType(), index), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="reader"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        protected virtual object ReadValue(DataType dataType, AbstractDriver driver, IDataReader reader, int index)
        {
            return reader.GetValue(index);
        }

        /// <summary>
        /// 空值安全的设置参数值方法
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="command"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public virtual void NullSafeSetParameter(DataType dataType, AbstractDriver driver, IDbCommand command, int index, object value)
        {
            if (value == null)
            {
                ((IDataParameter)command.Parameters[index]).Value = DBNull.Value;
            }
            else
            {
                SetParameter(dataType, driver, (IDataParameter)command.Parameters[index], index, value);
            }
        }

        /// <summary>
        /// 设置参数值
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="parameter"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        protected virtual void SetParameter(DataType dataType, AbstractDriver driver, IDataParameter parameter, int index, object value)
        {
            parameter.Value = value;
        }

        /// <summary>
        /// 是否是大数据
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <returns></returns>
        public virtual bool IsBlob(DataType dataType, AbstractDriver driver)
        {
            return false;
        }

        /// <summary>
        /// 将值转换为Sql语句
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public abstract string ObjectToSql(DataType dataType, AbstractDriver driver, object value);
    }
}
