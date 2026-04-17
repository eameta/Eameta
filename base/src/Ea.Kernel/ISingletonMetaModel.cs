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

namespace Ea
{
    /// <summary>
    /// 单键元模型（仅有一个实例的主要元模型）
    /// </summary>
    public interface ISingletonMetaModel : IPrimaryMetaModel
    {
        /// <summary>
        /// 是否为空模型（即使没有元数据，单件元模型也会自动产生空模型，所以需要标明这种空模型）
        /// </summary>
        bool IsEmpty { get; }
    }
}