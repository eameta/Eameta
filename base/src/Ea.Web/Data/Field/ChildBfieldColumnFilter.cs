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

using Ea.Data;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 子表列过滤器
    /// </summary>
    internal static class ChildBfieldColumnFilter
    {
        /// <summary>
        /// 判断子表字段是否不生成列：主键字段、所属主表字段、顺序字段、与主表同步的字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="childBfield">子表字段（用于取所属子表关系）</param>
        /// <param name="bfield">待判断的子表字段</param>
        /// <returns>true 表示该字段不生成列</returns>
        internal static bool IsIgnored(IRunningContext runningContext, AbstractChildBfield childBfield, Bfield bfield)
        {
            if (childBfield == null || bfield == null)
            {
                return false;
            }

            Bentity childBentity = childBfield.ChildBentity;

            // 主键字段
            if (bfield == childBentity.IdBfield)
            {
                return true;
            }

            // 所属主表字段
            if (bfield == childBentity.ParentBfield)
            {
                return true;
            }

            // 顺序字段
            EntityField ordinalField = childBfield.EntityChild.OrdinalField;
            if (ordinalField != null && bfield.EntityFields.Contains(ordinalField))
            {
                return true;
            }

            // 与主表同步的字段
            return bfield is AbstractNativeBfield nativeBfield && nativeBfield.HasSameAsParentBfield(runningContext);
        }
    }
}
