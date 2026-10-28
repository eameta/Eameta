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
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IEntityService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 实体表配置器
        /// </summary>
        EntityConfigurator Configurator { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        Entity Get(int sn);

        /// <summary>
        /// 获取指定名称的实体表
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Entity Get(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out Entity entity);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        Entity GetByShortKey(string shortKey);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        bool ContainsShortKey(string shortKey);
    }
}
