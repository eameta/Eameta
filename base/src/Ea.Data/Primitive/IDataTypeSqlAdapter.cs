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

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 基础数据类型的Sql适配器
    /// </summary>
    public interface IDataTypeSqlAdapter
    {
        /// <summary>
        /// 基础数据类型
        /// </summary>
        Type Type { get; }

        /// <summary>
        /// 空值安全的读取方法，将数据库空值转换为null
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="reader"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        object NullSafeGet(DataType dataType, AbstractDriver driver, IDataReader reader, string name);

        /// <summary>
        /// 空值安全的读取方法，将数据库空值转换为null
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="reader"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        object NullSafeGet(DataType dataType, AbstractDriver driver, IDataReader reader, int index);

        /// <summary>
        /// 空值安全的设置参数值方法
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="command"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        void NullSafeSetParameter(DataType dataType, AbstractDriver driver, IDbCommand command, int index, object value);

        /// <summary>
        /// 是否是大数据
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <returns></returns>
        bool IsBlob(DataType dataType, AbstractDriver driver);

        /// <summary>
        /// 将值转换为Sql语句
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        string ObjectToSql(DataType dataType, AbstractDriver driver, object value);
    }
}
