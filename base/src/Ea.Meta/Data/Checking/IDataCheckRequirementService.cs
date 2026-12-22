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

using System.Collections.Generic;

namespace Ea.Data.Checking
{
    /// <summary>
    /// 数据检查要求服务（汇总各提供器给出的检查要求）
    /// </summary>
    public interface IDataCheckRequirementService
    {
        /// <summary>
        /// 获取指定实体在修改时需要做旧值检查的字段名集合
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns>无要求时返回空集合</returns>
        ICollection<string> GetCheckVersionFieldNames(string entityName);

        /// <summary>
        /// 判断指定实体在删除时是否要求检查影响记录数
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        bool IsDeleteRowsCheckRequired(string entityName);
    }
}
