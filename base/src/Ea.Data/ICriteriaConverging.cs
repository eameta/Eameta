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
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 常用聚合查询
    /// </summary>
    public interface ICriteriaConverging
    {
        /// <summary>
        /// 合计
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        object Sum( string fieldName );

        /// <summary>
        /// 合计
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object Sum( Expression expression );

        /// <summary>
        /// 最小值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        object Min( string fieldName );

        /// <summary>
        /// 最小值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object Min( Expression expression );

        /// <summary>
        /// 最大值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        object Max( string fieldName );

        /// <summary>
        /// 最大值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object Max( Expression expression );

        /// <summary>
        /// 平均值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        object Average( string fieldName );

        /// <summary>
        /// 平均值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object Average( Expression expression );
    }
}
