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
using System.Globalization;
using Ea.Data.Driver;

namespace Ea.Data.Primitive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DateTimeOffsetTypeSqlAdapter : AbstractDataTypeSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof (DateTimeOffsetType); }
        }

        /// <summary>
        /// 该驱动的时间列是否**没有时区**信息（MySQL 的 datetime、SQLite 的 DATETIME）。
        /// 此类列上 DateTimeOffset 统一按 **UTC 墙钟时间** 存放：瞬时保真，偏移归一为 +00:00（偏移信息有损）。
        /// </summary>
        private static bool IsZoneLess(AbstractDriver driver)
        {
            return driver.DatabaseType == DatabaseType.MySql || driver.DatabaseType == DatabaseType.Sqlite;
        }

        /// <summary>
        /// 读取值（兼容仍未迁移为 datetimeoffset 的 datetime/datetime2 列，会读回 DateTime）
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="reader"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        protected override object ReadValue(DataType dataType, AbstractDriver driver, IDataReader reader, int index)
        {
            object value = reader.GetValue(index);

            if (value is DateTime dateTime)
            {
                if (IsZoneLess(driver))
                {
                    // 无时区列：写入的是 UTC 墙钟时间，补零偏移还原为同一瞬时
                    return new DateTimeOffset(DateTime.SpecifyKind(dateTime, DateTimeKind.Utc));
                }

                // 兼容列仍为 datetime2 等无偏移类型时读回的 DateTime（含边界哨兵值）
                return DateTimeUtil.ToDateTimeOffset(dateTime);
            }

            if (value is string text)
            {
                // 兼容以文本形式存放的值（例如 SQLite 中的历史数据）
                DateTimeOffset parsed;
                if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                {
                    return IsZoneLess(driver) ? parsed.ToUniversalTime() : parsed;
                }
            }

            return value;
        }

        /// <summary>
        /// 设置参数值。无时区列交给驱动的是 UTC 墙钟 DateTime：
        /// SQLite 等驱动不认识 DateTimeOffset，会退化为区域格式字符串，导致读回时无法按 DATETIME 列解析。
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="driver"></param>
        /// <param name="parameter"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        protected override void SetParameter(DataType dataType, AbstractDriver driver, IDataParameter parameter, int index, object value)
        {
            if (!IsZoneLess(driver))
            {
                parameter.Value = value;
                return;
            }

            // 取 UTC 墙钟时间并置为 Unspecified：System.Data.SQLite / MySql.Data 会按 DateTimeKind 做时区换算，
            // 带 Utc/Local 的 DateTime 会被转换后再落库（读回瞬时改变）；Unspecified 才会原样存储。
            parameter.Value = DateTime.SpecifyKind(((DateTimeOffset)value).UtcDateTime, DateTimeKind.Unspecified);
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
            DateTimeOffset dateTimeOffset = (DateTimeOffset)value;

            if (IsZoneLess(driver))
            {
                // 无时区列不接受偏移（MySQL 的 datetime 会报 Incorrect datetime value）
                DateTime utc = dateTimeOffset.UtcDateTime;

                return dataType.Length == DateTimeOffsetType.LOW_LENGTH
                    ? String.Concat("'", utc.ToString("yyyy-MM-ddTHH:mm:ss"), "'")
                    : String.Concat("'", utc.ToString("yyyy-MM-ddTHH:mm:ss.fffffff"), "'");
            }

            return dataType.Length == DateTimeOffsetType.LOW_LENGTH
                ? String.Concat("'", dateTimeOffset.ToString("yyyy-MM-ddTHH:mm:ssK"), "'")
                : String.Concat("'", dateTimeOffset.ToString("yyyy-MM-ddTHH:mm:ss.fffffffK"), "'");
        }
    }
}