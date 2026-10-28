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
using Ea.Meta;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBfieldIntercomputationService : IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <param name="bfieldIntercomputation"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        bool TryGet<T>(string entityName, string bfieldName, out T bfieldIntercomputation) where T : BfieldIntercomputation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="intercomputations"></param>
        /// <returns></returns>
        bool TryGetAll(string entityName, out ICollection<BfieldIntercomputation> intercomputations);

        /// <summary>
        /// 
        /// </summary>
        ICollection<BfieldIntercomputation> All { get; }
    }
}
