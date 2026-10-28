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

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ImplementMetaAccessObjectFactory : AbstractActuatorFactory<ImplementMetaAccessObject>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="subkey"></param>
        /// <param name="enableTransaction"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        protected override object Create(IRunningContext runningContext, object subkey, bool enableTransaction, out ITransaction transaction)
        {
            ImplementMetaAccessObject imao = new ImplementMetaAccessObject(runningContext, DataConfigurationSection.GetCurrent());
            transaction = enableTransaction ? imao.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted) : null;
            return imao;
        }
    }
}
