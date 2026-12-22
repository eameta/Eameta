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
using Ea.Data.Filling;

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 数值偏移目标模型
    /// </summary>
    public sealed class ExtremumTarget : BentityComputingTarget<ExtremumComputing>
    {
        private EntityFieldBits targetFieldBits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        public ExtremumTarget(string targetEntityName) : base(targetEntityName)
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

            foreach(ExtremumComputing computing in Computings)
            {
                foreach(ExtremumItem offsetItem in computing.Items)
                {
                    targetFieldBits.Set(offsetItem.TargetBfield.EntityField, true);

                    // 补充装填的目标字段同样由本模型写入，重算前需要一并清空
                    foreach (BentityFillingItem fillingItem in offsetItem.Filling.Items)
                    {
                        if (fillingItem is AbstractAnyToBfieldFillingItem anyToBfieldFillingItem
                            && anyToBfieldFillingItem.TargetBfield is AbstractFieldBfield fillingTargetBfield
                            && fillingTargetBfield.EntityField != null)
                        {
                            targetFieldBits.Set(fillingTargetBfield.EntityField, true);
                        }
                    }
                }
            }

            targetFieldBits = targetFieldBits.AsReadOnly();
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

            // 清空重算涉及到的所有字段
            foreach(EntityField targetField in targetFieldBits.GetFields())
            {
                data[targetField.Index] = targetField.DataType.DefaultValue;
            }

            // 逐一调用偏移
            foreach(ExtremumComputing computing in Computings)
            {
                try
                {
                    computing.Recompute(runningContext, data, Comb.Empty);
                }
                catch (Exception ex)
                {
                    throw new EaException(String.Format("调用极值联动模型“{0}”定位目标数据时发生异常。", computing.GetDesigningDisplayName(runningContext)), ex);
                }
            }
        }
    }
}
