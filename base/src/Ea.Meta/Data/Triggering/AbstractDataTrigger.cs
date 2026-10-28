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
using System.Reflection;
using System.Text;
using Ea.Data;
using Ea.Logging;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDataTrigger: IDataTrigger
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entityName"></param>
        /// <param name="dataStatus"></param>
        /// <param name="fieldBits"></param>
        /// <param name="stage"></param>
        protected AbstractDataTrigger(Comb id, string entityName, DataStatus dataStatus, EntityFieldBits fieldBits, DataTriggerStage stage)
        {
            if (dataStatus == DataStatus.Existing)
            {
                ArgumentValidation.CheckNull(nameof(fieldBits), fieldBits);
                if (fieldBits.Entity.Name != entityName)
                {
                    throw new CodeException($"{entityName}!={fieldBits.Entity.Name}，请检查代码。");
                }
            }

            Id = id;
            EntityName = entityName;
            DataStatus = dataStatus;
            FieldBits = fieldBits;
            Stage = stage;
        }

        /// <summary>
        /// 标识
        /// </summary>
        public Comb Id
        {
            get;
        }

        /// <summary>
        /// 数据表
        /// </summary>
        public string EntityName
        {
            get;
        }

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus
        {
            get;
        }

        /// <summary>
        /// 侦听字段（即修改时发生变化的字段）
        /// </summary>
        public EntityFieldBits FieldBits
        {
            get;
        }

        /// <summary>
        /// 触发时机
        /// </summary>
        public DataTriggerStage Stage
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual IPrimaryMetaModel SourceMetaModel
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public virtual string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType()) ?? GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesigningComment(IRunningContext runningContext)
        {
            List<string> comments = new List<string>();
            AddDesigningComment(runningContext, comments);
            return CUtil.Join(comments, ", ");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="comments"></param>
        protected virtual void AddDesigningComment(IRunningContext runningContext, List<string> comments)
        {
            string detail = runningContext.Kernel.Resource.GetDetail(GetType());
            if (!string.IsNullOrEmpty(detail))
            {
                comments.Add(detail);
            }
        }

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        void IDataTrigger.Trigger(IRunningContext runningContext, Edata data)
        {
            if (data.Status != DataStatus || (DataStatus == DataStatus.Existing && !data.IsUpdated(FieldBits)))
            {
                if (Logger.IsDebugEnabled)
                {
                    Logger.Debug($"数据{data.DataKey}的侦听器{GetDesigningDisplayName(runningContext)}被跳过，因为数据状态{data.Status} != {DataStatus}或侦听项不匹配。");
                    Logger.StartStop($"数据{data.DataKey}的侦听器{GetDesigningDisplayName(runningContext)}被跳过，因为数据状态{data.Status} != {DataStatus}或侦听项不匹配。");
                }
                return;
            }

            try
            {
                using (PerformanceLog log = new PerformanceLog(Logger, $"触发{GetDesigningDisplayName(runningContext)}"))
                {
                    Trigger(runningContext, data);
                }
            }
            catch(Exception ex)
            {
                throw new EaException($"Trigger {GetDesigningDisplayName(runningContext)} fail to execute (Data = {data.DataKey}).", ex);
            }
        }

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected abstract void Trigger(IRunningContext runningContext, Edata data);
    }
}
