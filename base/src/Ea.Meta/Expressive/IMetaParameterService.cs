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
using Ea.Data;
using Ea.Meta;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMetaParameterService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        AbstractMetaParameter Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out AbstractMetaParameter parameter);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        List<AbstractMetaParameter> GetAll(Comb moduleId);

        /// <summary>
        /// 
        /// </summary>
        ICollection<AbstractMetaParameter> Parameters { get; }

        /// <summary>
        /// 
        /// </summary>
        ICollection<AbstractMetaParameter> NouserParameters { get; }

        /// <summary>
        /// 
        /// </summary>
        ICollection<AbstractMetaParameter> UserParameters { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isUser"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        ICollection<AbstractMetaParameter> GetParameters(bool? isUser, ref PagingInfo pagingInfo);
    }
}
