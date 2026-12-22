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
using Ea.Data.Checking;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 数值偏移联动的数据检查要求提供器
    /// </summary>
    internal sealed class NumericOffsetCheckRequirementProvider : IDataCheckRequirementProvider
    {
        /// <summary>
        /// 获取全部实体的数据检查要求
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IEnumerable<DataCheckRequirement> GetAll(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            List<DataCheckRequirement> requirements = new List<DataCheckRequirement>();
            IBentityComputingService computingService = runningContext.Service<IBentityComputingService>();
            foreach (NumericOffsetComputing computing in computingService.GetAll<NumericOffsetComputing>())
            {
                if (computing == null || String.IsNullOrEmpty(computing.SourceEntityName))
                {
                    continue;
                }

                // 数值偏移联动的来源表：
                // 修改时需对参与偏移计算的来源字段做旧值检查；
                // 删除时必须校验删除影响记录数（删除未生效时不能继续执行后续偏移）。
                requirements.Add(new DataCheckRequirement(
                    computing.SourceEntityName,
                    computing.GetSourceCheckVersionFieldNames(),
                    true));
            }
            return requirements;
        }
    }
}
