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
using Ea.Data;
using Ea.Data.Operational;
using Ea.Meta;

namespace Ea.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public interface IOperationService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Operation Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        T Get<T>(Comb id) where T : Operation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out Operation operation);

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        T GetByShortKey<T>(string shortKey) where T : Operation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        bool ContainsShortKey(string shortKey);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        IList<Operation> GetOperationsByModule(Comb moduleId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IList<Operation> GetOperationsByGroup(Comb groupId);

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<Operation> Operations { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IEnumerable<T> GetOperations<T>() where T : Operation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        ICollection<Operation> GetOperations(ref PagingInfo pagingInfo);
    }
}
