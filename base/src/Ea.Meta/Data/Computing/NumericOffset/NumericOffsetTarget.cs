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
using Ea.Properties;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 数值偏移目标模型
    /// </summary>
    public sealed class NumericOffsetTarget : BentityComputingTarget<NumericOffsetComputing>
    {
        private EntityFieldBits targetFieldBits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        public NumericOffsetTarget(string targetEntityName) : base(targetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityFieldBits TargetFieldBits
        {
            get { return targetFieldBits; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeImpl(IRunningContext runningContext)
        {
            base.InitializeImpl(runningContext);

            targetFieldBits = new EntityFieldBits(runningContext.Service<IEntityService>().Get(TargetEntityName));

            foreach(NumericOffsetComputing computing in Computings)
            {
                foreach(NumericOffsetItem offsetItem in computing.Items)
                {
                    targetFieldBits.Set(offsetItem.TargetBfield.EntityField, true);
                }
            }

            targetFieldBits = targetFieldBits.AsReadOnly();
        }

        /// <summary>
        /// 获取数值偏移目标批处理任务共享的数据库锁资源名（按目标实体区分）
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        internal static string GetBatchProcessingLockResourceName(string targetEntityName)
        {
            return "NumericOffsetBatchProcessing:" + (targetEntityName ?? String.Empty);
        }

        /// <summary>
        /// 获取需要强制版本检查的偏移目标字段名集合
        /// </summary>
        /// <returns>没有偏移项时返回空引用</returns>
        internal ICollection<string> GetCheckVersionFieldNames()
        {
            HashSet<string> fieldNames = new HashSet<string>();
            foreach (NumericOffsetComputing computing in Computings)
            {
                foreach (NumericOffsetItem item in computing.Items)
                {
                    if (item.TargetBfield == null || item.TargetBfield.EntityField == null)
                    {
                        continue;
                    }

                    fieldNames.Add(item.TargetBfield.EntityField.Name);
                }
            }

            return fieldNames.Count == 0 ? null : fieldNames;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void Recompute(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);
            NumericOffsetComputing.EnsureInTransaction(runningContext, Resources.Ex_Ea_Data_Computing_NumericOffset_NumericOffsetComputing_TransactionRequired);

            // 清空重算涉及到的所有字段
            foreach(EntityField targetField in targetFieldBits.GetFields())
            {
                data[targetField.Index] = targetField.DataType.DefaultValue;
            }

            // 逐一调用偏移
            foreach(NumericOffsetComputing computing in Computings)
            {
                try
                {
                    computing.Offset(runningContext, data);
                }
                catch (Exception ex)
                {
                    throw new EaException(String.Format("调用数值偏移联动模型“{0}”偏移目标数据时发生异常。", computing.GetDesigningDisplayName(runningContext)), ex);
                }
            }
        }
    }
}
