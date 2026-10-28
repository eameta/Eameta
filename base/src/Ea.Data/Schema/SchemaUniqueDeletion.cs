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
    /// 字段唯一约束删除
    /// </summary>
    sealed class SchemaUniqueDeletion
    {
        private readonly string name;
        private readonly string brief;

        /// <summary>
        /// 字段唯一约束删除
        /// </summary>
        /// <param name="name"></param>
        /// <param name="brief"></param>
        public SchemaUniqueDeletion(string name, string brief)
        {
            this.name = name;
            this.brief = brief;
        }

        /// <summary>
        /// 约束名
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 说明
        /// </summary>
        public string Brief
        {
            get { return brief; }
        }
    }
}
