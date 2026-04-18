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

using Ea.Authorization.Field;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public interface IRight
    {
        /// <summary>
        /// 检查权限项的值（权限项包括：权限点、操作）
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        bool Check(Comb itemId);

        /// <summary>
        /// 检查字段权限范围
        /// </summary>
        /// <param name="entityName">表名</param>
        /// <param name="fieldName">字段名</param>
        /// <returns></returns>
        BfieldPurviewTypes Check(string entityName, string fieldName);
    }
}
