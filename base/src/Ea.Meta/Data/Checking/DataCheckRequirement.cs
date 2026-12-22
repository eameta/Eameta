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

namespace Ea.Data.Checking
{
    /// <summary>
    /// 实体的数据检查要求（由各联动模型/扩展模型提供）
    /// </summary>
    public sealed class DataCheckRequirement
    {
        /// <summary>
        /// 创建数据检查要求
        /// </summary>
        /// <param name="entityName">实体表名</param>
        /// <param name="checkVersionFieldNames">修改时需要做旧值检查的字段名集合</param>
        /// <param name="checkDeleteRows">删除时是否要求检查影响记录数</param>
        public DataCheckRequirement(string entityName, IEnumerable<string> checkVersionFieldNames, bool checkDeleteRows)
        {
            EntityName = entityName;
            CheckVersionFieldNames = new List<string>(checkVersionFieldNames ?? new string[0]).AsReadOnly();
            CheckDeleteRows = checkDeleteRows;
        }

        /// <summary>
        /// 实体表名
        /// </summary>
        public string EntityName { get; }

        /// <summary>
        /// 修改时需要做旧值检查的字段名集合
        /// </summary>
        public ICollection<string> CheckVersionFieldNames { get; }

        /// <summary>
        /// 删除时是否要求检查影响记录数
        /// </summary>
        public bool CheckDeleteRows { get; }
    }
}
