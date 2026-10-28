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
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class MetaModelRequiresAttribute: Attribute
    {
        private readonly Type[] modelTypes;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelTypes">依赖模型类型数组，注意这里必须是主模型，不能是二级模型，因为二级模型无法按类型查找。</param>
        public MetaModelRequiresAttribute(params Type[] modelTypes)
        {
            this.modelTypes = modelTypes;
        }

        /// <summary>
        /// 依赖模型类型数组，注意这里必须是主模型（或主模型的派生类型），不能是二级模型，因为二级模型无法按类型查找。
        /// </summary>
        public Type[] ModelTypes
        {
            get { return modelTypes; }
        }
    }
}
