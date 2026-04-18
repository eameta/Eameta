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
    public interface IBentityIntercomputationService : IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        T Get<T>(Comb id) where T: AbstractBentityIntercomputation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="bentityIntercomputation"></param>
        /// <returns></returns>
        bool TryGet<T>(Comb id, out T bentityIntercomputation) where T: AbstractBentityIntercomputation;

        /// <summary>
        /// 
        /// </summary>
        ICollection<AbstractBentityIntercomputation> Intercomputations { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="intercomputations"></param>
        /// <returns></returns>
        bool TryGetAll(string entityName, out IList<AbstractBentityIntercomputation> intercomputations);
    }
}
