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
using Ea.Collections;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Triggering;

namespace Ea.Data.Listening
{
    /// <summary>
    /// 数据侦听器的触发器提供器
    /// </summary>
    sealed class DataListeningTriggerProvider: AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            AddOnlyCollection<IDataTrigger> triggers = new AddOnlyCollection<IDataTrigger>();
            foreach(DataListening dataListening in runningContext.Service<IDataListeningService>().Listenings)
            {
                AddTriggers(triggers, dataListening);
            }
            return triggers;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="triggers"></param>
        /// <param name="dataListening"></param>
        private static void AddTriggers(ICollection<IDataTrigger> triggers, DataListening dataListening)
        {
            Comb templateId = dataListening.Id;

            if (dataListening.IsSupportNew)
            {
                Comb id = templateId.Xor(DataStatus.New);
                triggers.Add(new DataListeningTrigger(id, dataListening, DataStatus.New));
            }

            if (dataListening.IsSupportDeleting)
            {
                Comb id = templateId.Xor(DataStatus.Deleting);
                triggers.Add(new DataListeningTrigger(id, dataListening, DataStatus.Deleting));
            }

            if (dataListening.IsSupportExisting)
            {
                Comb existingTemplateId = templateId.Xor(DataStatus.Existing);
                foreach(JoinEntityFieldBits joinEntityFieldBits in dataListening.ListenedSourceFieldBits)
                {
                    Comb id = existingTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
                    triggers.Add(new DataListeningTrigger(id, dataListening, joinEntityFieldBits));
                }
            }
        }
    }
}
