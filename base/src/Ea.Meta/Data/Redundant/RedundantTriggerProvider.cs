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

using System.Collections.Generic;
using Ea.Data.Triggering;

namespace Ea.Data.Redundant
{
    /// <summary>
    /// 冗余字段触发器提供器：冗余来源数据变化后，回写所有引用该数据的冗余字段。
    /// 无需注册：DataTriggerService 会扫描全部 AbstractDataTriggerProvider 的实现。
    /// </summary>
    internal sealed class RedundantTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            List<IDataTrigger> triggers = new List<IDataTrigger>();
            foreach (RedundantSubscribing subscribing in runningContext.Service<RedundantService>().Subscribings)
            {
                // 同一冗余关联字段上的多个冗余字段已在 RedundantService 中合并为一个订阅
                triggers.Add(new RedundantTrigger(subscribing));
            }
            return triggers;
        }
    }
}
