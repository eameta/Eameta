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
using Ea.Web.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 获取字典整数键和标志数组
    /// </summary>
    [QueryString(PARAM_ENTITY, typeof(int), true, CommentRes = nameof(Resources.TypeRes_Ea_Web_Data_GetIntIdTokens_entity))]
    [GuidAttribute("5bf06c03-05af-426b-b819-3815b391d0f6")] //036cf05baf056b42b8193815b391d0f6
    public sealed class GetIntIdTokens : AbstractApiHandler<IntIdTokenArrayApiReturn, IntIdTokenArray>
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ENTITY = "entity";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override IntIdTokenArray Process()
        {
            int entitySn = QueryString.Get<int>(PARAM_ENTITY);
            return IntIdUtil.GetIntIdTokenArray(RunningContext, GetEntity(entitySn).Name);
        }
    }
}
