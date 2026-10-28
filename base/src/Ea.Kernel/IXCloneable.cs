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

namespace Ea
{
    /// <summary>
    /// 高级克隆接口
    /// </summary>
    public interface IXCloneable
    {
        /// <summary>
        /// 高级克隆
        /// </summary>
        /// <param name="cloneContext">克隆上下文</param>
        /// <param name="deepClone">深度克隆</param>
        /// <returns></returns>
        object Clone( CloneContext cloneContext, bool deepClone );
    }
}
