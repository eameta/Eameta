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
using System.Collections;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityMetaModelProvider: AbstractPrimaryMetaModelProvider<Bentity>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityMetaModelProvider()
            : base(Bentity.META_PATH_ROOT, true, MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IBentityService); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override IMetaModel[] GetCascadingModels(IRunningContext runningContext, Bentity model)
        {
            return new IMetaModel[] { model.Entity };
        }
    }
}
