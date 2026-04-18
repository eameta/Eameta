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
using System.Data;

namespace Ea.Data.Importable.Source
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ImportPlanSourceAccessObjectFactory : IActuatorFactory
    {
        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return typeof(ImportPlanSourceAccessObject); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="subkey"></param>
        /// <param name="startTransaction"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public object Create(IRunningContext runningContext, object subkey, bool startTransaction, out ITransaction transaction)
        {
            Importion importion = (Importion)runningContext.GetObject(Importion.KEY_IMPORTION);

            ImportPlanSourceAccessObject idsao = new ImportPlanSourceAccessObject(runningContext, importion);
            if (startTransaction)
            {
                transaction = idsao.BeginTransaction(IsolationLevel.ReadUncommitted);
            }
            else
            {
                transaction = null;
            }
            return idsao;
        }
    }
}