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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SsoClientTriggerProvider : AbstractDataTriggerProvider
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            SsoClientBentitySpec bentitySpec;
            if (!BentitySpec.TryGetValid<SsoClientBentitySpec>(runningContext, out bentitySpec))
            {
                return triggers;
            }

            try
            {
                triggers.Add(new DataTrigger(Comb.NewComb("03933c5a5dc3464fa183cb3f0ddc2311"), bentitySpec.Bentity, DataStatus.New, null, DataTriggerStage.After));
                triggers.Add(new DataTrigger(Comb.NewComb("03933c5ab3eda0468e08bf0afc0e5a99"), bentitySpec.Bentity, DataStatus.Existing, bentitySpec.FieldBits, DataTriggerStage.After));
                triggers.Add(new DataTrigger(Comb.NewComb("03933c5aec4b78438e0aeb97abdfad4d"), bentitySpec.Bentity, DataStatus.Deleting, null, DataTriggerStage.After));
            }
            catch (Exception ex)
            {
                Logger.Error("Fail to create trigger.", ex);
            }

            return triggers;
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class DataTrigger : AbstractDataTrigger
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <param name="bentity"></param>
            /// <param name="dataStatus"></param>
            /// <param name="fieldBits"></param>
            /// <param name="stage"></param>
            public DataTrigger(Comb id, Bentity bentity, DataStatus dataStatus, EntityFieldBits fieldBits, DataTriggerStage stage)
                : base(id, bentity.EntityName, dataStatus, fieldBits, stage)
            {
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="data"></param>
            /// <exception cref="NotImplementedException"></exception>
            protected override void Trigger(IRunningContext runningContext, Edata data)
            {
                runningContext.ReleaseService<SsoClientService>();
            }
        }
    }
}
