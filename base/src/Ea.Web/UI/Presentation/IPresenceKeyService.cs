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

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPresenceKeyService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        ICollection<PresenceKey> Keys { get; }

        /// <summary>
        /// 获取指定类型的所有布局标识
        /// </summary>
        /// <param name="type">布局标识类型</param>
        /// <returns></returns>
        IList<PresenceKey> GetAll(Type type);

        /// <summary>
        /// 获取指定类型的所有布局标识
        /// </summary>
        /// <typeparam name="T">布局标识类型</typeparam>
        /// <returns></returns>
        IList<T> GetAll<T>() where T: PresenceKey;
    }
}
