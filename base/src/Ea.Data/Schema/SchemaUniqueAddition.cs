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
using System.Text;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 字段唯一约束新增
    /// </summary>
    sealed class SchemaUniqueAddition
    {
        /// <summary>
        /// 字段唯一约束新增
        /// </summary>
        /// <param name="name"></param>
        /// <param name="fieldNames"></param>
        /// <param name="entityName"></param>
        /// <param name="brief"></param>
        public SchemaUniqueAddition(string name, IList<string> fieldNames, string entityName, string brief)
        {
            Name = name;
            FieldNames = fieldNames;
            EntityName = entityName;
            Brief = brief;
        }

        /// <summary>
        /// 唯一约束名
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<string> FieldNames
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
        }

        /// <summary>
        /// 说明
        /// </summary>
        public string Brief
        {
            get;
        }
    }
}
