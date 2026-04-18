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
using System.Linq;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class RequestInquiry : AbstractInquiry, IRequestInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="traceId"></param>
        /// <returns></returns>
        public SimpleTableRow Get(IRunningContext runningContext, Comb traceId)
        {
            // 从当前获取
            Edata data = NullSafeGet(runningContext, null, traceId);
            if (data == null )
            {
                // 找不到时，确保缓冲写入后再查
                Log.FlushBuffers();
                data = NullSafeGet(runningContext, null, traceId);
            }

            // 当前找不到，则尝试在备份中查找
            if (data == null)
            {
                List<LogFileInfo> backupFileInfos = SqliteRequestPersistence.GetAllBackupFiles().ToList();
                backupFileInfos.Sort((info1, info2) => Comparer<DateTime>.Default.Compare(info2.LastWriteTime, info1.LastWriteTime));
                foreach (LogFileInfo backupFileInfo in backupFileInfos)
                {
                    data = NullSafeGet(runningContext, backupFileInfo.Name, traceId);
                    if (data != null)
                    {
                        break;
                    }
                }
            }

            return data?.ToSimpleTableRow();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <param name="traceId"></param>
        /// <returns></returns>
        private Edata NullSafeGet(IRunningContext runningContext, string backupName, Comb traceId)
        {
            AbstractSqliteLogPersistence persistence = GetPersistence(runningContext, backupName);
            Expression condition = VariableExpression.Eq(CommonPersistence.FIELD_TRACE_ID, traceId);
            return persistence.First(runningContext, condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <returns></returns>
        protected override AbstractSqliteLogPersistence GetPersistence(IRunningContext runningContext, string backupName)
        {
            return SqliteRequestPersistence.GetInstance(runningContext, backupName);
        }
    }
}