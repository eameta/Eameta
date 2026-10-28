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
using System.Diagnostics;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractMetaCommand: AbstractCommand
    {
        private readonly MetaStoreType storeType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        protected AbstractMetaCommand(MetaStoreType storeType)
        {
            Debug.Assert(storeType != MetaStoreType.None);
            this.storeType = storeType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected AbstractMetaAccessObject GetMao()
        {
            return ((AbstractMetaStorage) MetaUtil.GetStorage(Kernel, storeType)).GetMao(RunningContext);
        }
    }
}
