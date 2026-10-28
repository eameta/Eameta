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
using System.Data;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class TimeTypeSqlAdapter : AbstractDataTypeSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof (TimeType); }
        }

        /// <summary>
        /// 设置参数值（TimeOnly 转换为数据库驱动可绑定的 TimeSpan）
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="parameter"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        protected override void SetParameter(DataType dataType, AbstractDriver driver, IDataParameter parameter, int index, object value)
        {
            TimeOnly time = (TimeOnly) value;
            if (driver.DatabaseType == DatabaseType.Sqlite)
            {
                // SQLite 不认识 DbType.Time/TimeSpan，改用 DateTime（最小日期 + 时间）承载，
                // DbType 由 SqliteDriver.ProcessDbDataParameter 统一映射为 DateTime；其余数据库使用标准 TimeSpan。
                base.SetParameter(dataType, driver, parameter, index, DateOnly.MinValue.ToDateTime(time));
            }
            else
            {
                base.SetParameter(dataType, driver, parameter, index, time.ToTimeSpan());
            }
        }

        /// <summary>
        /// 读取值（将数据库返回的 TimeSpan/DateTime/字符串转换为 TimeOnly）
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="reader"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override object ReadValue(DataType dataType, AbstractDriver driver, IDataReader reader, int index)
        {
            object value = base.ReadValue(dataType, driver, reader, index);
            switch (value)
            {
                case TimeOnly timeOnly:
                    return timeOnly;
                case TimeSpan timeSpan:
                    return TimeOnly.FromTimeSpan(timeSpan);
                case DateTime dateTime:
                    return TimeOnly.FromDateTime(dateTime);
                case string text:
                    return TimeOnly.Parse(text);
                default:
                    return value;
            }
        }

        /// <summary>
        /// 转换对象为数据库字符串
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string ObjectToSql(DataType dataType, AbstractDriver driver, object value)
        {
            return String.Concat("'", ((TimeOnly) value).ToString("HH:mm:ss"), "'");
        }
    }
}