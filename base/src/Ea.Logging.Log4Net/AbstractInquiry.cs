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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractInquiry : ICommonLogInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <returns></returns>
        protected abstract AbstractSqliteLogPersistence GetPersistence(IRunningContext runningContext, string backupName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public SimpleTable List(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, PagingInfo pagingInfo)
        {
            AbstractSqliteLogPersistence persistence = GetPersistence(runningContext, filtercondition.BackupName);
            SimpleTable result = new SimpleTable(persistence.GetEntity(runningContext).ToSimpleTableDefine());
            foreach (Edata data in persistence.List(runningContext, filtercondition, null, ref pagingInfo))
            {
                result.AddRow(data.ToSimpleTableRow(result));
            }
            result.PagingInfo = pagingInfo;
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public SimpleTableRow Get(IRunningContext runningContext, string backupName, Comb id)
        {
            AbstractSqliteLogPersistence persistence = GetPersistence(runningContext, backupName);
            return persistence.Get(runningContext, id).ToSimpleTableRow();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="runningNumber"></param>
        /// <param name="nextId"></param>
        /// <returns></returns>
        public bool TryGetNext(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, long runningNumber, out Comb nextId)
        {
            AbstractSqliteLogPersistence persistence = GetPersistence(runningContext, filtercondition.BackupName);
            return persistence.TryGetNext(runningContext, filtercondition, runningNumber, out nextId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="runningNumber"></param>
        /// <param name="previousId"></param>
        /// <returns></returns>
        public bool TryGetPrevious(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, long runningNumber, out Comb previousId)
        {
            AbstractSqliteLogPersistence persistence = GetPersistence(runningContext, filtercondition.BackupName);
            return persistence.TryGetPrevious(runningContext, filtercondition, runningNumber, out previousId);
        }
    }
}