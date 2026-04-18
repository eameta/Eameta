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

using Ea.Data.Driver;
using System;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 数据库对象名
    /// </summary>
    public sealed class DbObjectName
    {
        /// <summary>
        /// 数据库对象名
        /// </summary>
        /// <param name="value"></param>
        public DbObjectName(string value)
        {
            Value = value;
        }

        /// <summary>
        /// 数据库对象名
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="value"></param>
        public DbObjectName(AbstractDriver driver, string value)
        {
            Value = value;
            QuotedValue = driver.QuoteName(Value);
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string QuotedValue
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <returns></returns>
        public override string ToString()
        {
            return QuotedValue ?? Value;
        }
    }
}