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

using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentitySpecService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 获取指定类型的有效表规格，找不到或表规格无效时抛出异常
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T GetValid<T>() where T : BentitySpec;

        /// <summary>
        /// 获取指定类型的有效表规格，找不到或表规格无效时抛出异常
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        BentitySpec GetValid(Type type);

        /// <summary>
        /// 获取指定标识的有效表规格，找不到或表规格无效时抛出异常
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        BentitySpec GetValid(Comb id);

        /// <summary>
        /// 尝试获取指定类型的表规格，找不到或表规格无效时，返回假
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bentitySpec"></param>
        /// <returns></returns>
        bool TryGetValid<T>(out T bentitySpec) where T : BentitySpec;

        /// <summary>
        /// 尝试获取有效的表规格
        /// </summary>
        /// <param name="type"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        bool TryGetValid(Type type, out BentitySpec spec);

        /// <summary>
        /// 指定类型的表规格是否有效
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        bool IsValid(Type type);

        /// <summary>
        /// 尝试获取表规格
        /// </summary>
        /// <param name="type"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        bool TryGet(Type type, out BentitySpec spec);

        /// <summary>
        /// 获取全部表规格（包括无效规格）
        /// </summary>
        /// <returns></returns>
        ICollection<BentitySpec> GetAll();

        /// <summary>
        /// 是否含有指定表的表规格
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        bool Contains(string entityName);

        /// <summary>
        /// 获取Id对应的表规格类型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Type GetType(Comb id);
    }
}
