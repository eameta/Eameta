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

using Ea.Data.Expressive;
using Ea.Data.Island;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractInnercomputing : IInnercomputing, IDesigningDisplayName, IDesigningPrompt
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly JoinEntityFieldBits dependentFields;
        private readonly IEnumerable<EntityField> affectedFields;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dependentFields"></param>
        /// <param name="affectedFields"></param>
        protected AbstractInnercomputing(string key, JoinEntityFieldBits dependentFields, IEnumerable<EntityField> affectedFields)
        {
            this.dependentFields = dependentFields;
            this.affectedFields = affectedFields;
            Key = key;
        }

        /// <summary>
        /// 实体表名
        /// </summary>
        public string EntityName
        {
            get { return DependentFields.Entity.Name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Key
        {
            get;
            private set;
        }

        /// <summary>
        /// 依赖字段范围
        /// </summary>
        public JoinEntityFieldBits DependentFields
        {
            get { return dependentFields; }
        }

        /// <summary>
        /// 影响字段范围
        /// </summary>
        public IEnumerable<EntityField> AffectedFields
        {
            get { return affectedFields; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool InteractiveOnly
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string IDesigningDisplayName.GetDesigningDisplayName(IRunningContext runningContext)
        {
            return GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType()) ?? GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string IDesigningPrompt.GetDesigningPrompt(IRunningContext runningContext)
        {
            return GetDesigningPrompt(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string GetDesigningPrompt(IRunningContext runningContext)
        {
            return String.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="islandBatcher"></param>
        /// <param name="start"></param>
        /// <param name="updatedFields"></param>
        void IInnercomputing.Execute(IRunningContext runningContext, DataIslandBatcher islandBatcher, Edata start, EntityFieldBits updatedFields)
        {
            Logger.Start($"IIntercomputing execute {start.DataKey} {GetDesigningDisplayName(runningContext)}", "IIntercomputing", "IIntercomputing execute");
            try
            {
                if (Logger.IsDebugEnabled)
                {
                    Logger.Debug($"IIntercomputing execute {start.DataKey} by {CUtil.Join(updatedFields.GetFieldNames(), Formatter.COMMA)} \n {start.DebuggerCurrent}");
                }
                if (DependentFields == null || DependentFields.JoinSequence == null || DependentFields.JoinSequence.IsEmpty)
                {
                    Execute(runningContext, start, updatedFields);
                }
                else
                {
                    // 比如：子表字段变化，触发主表的聚合计算
                    JoinSequence joinSequence = DependentFields.JoinSequence.Reverse();
                    foreach (Edata data in new DataIslandInquiry(runningContext).GetJoinings(runningContext, start.DataKey, joinSequence))
                    {
                        Execute(runningContext, data, null);
                    }
                }
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected abstract void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields);

        /// <summary>
        /// 循环依赖
        /// </summary>
        bool IInnercomputing.CyclicDependency
        {
            get;
            set;
        }
    }
}
