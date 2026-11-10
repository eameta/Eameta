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

using Ea.Data;
using Ea.Data.Operational;
using Ea.Operational;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Workflowing.Persistent;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d6109103-a6d7-4168-9aac-53ee25af69be")] //039110d6d7a668419aac53ee25af69be
    public sealed class ActivityInstanceProcessResponderExtension: AbstractDetailResponderExtension, IEdataLocalizer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        void IEdataLocalizer.AddParametersTo(IRunningContext runningContext, DataKey dataKey, NameObjectCollection parameters)
        {
            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(runningContext);
            Edata data = Inquiry.Get(runningContext, dataKey);
            parameters.Add(WebParms.WORKFLOW_INSTANCE, dataKey.Id);
            parameters.Add(WebParms.WORKFLOW, data.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName));
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string EntityName
        {
            get => Bentity?.EntityName;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Comb OperationId
        {
            get => Operation == null ? Comb.Empty : Operation.Id;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Bentity GetBentity(IRunningContext runningContext)
        {
            return BentitySpec.Get<WorkflowBentitySpec>(runningContext).Bentity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Operation GetOperation(IRunningContext runningContext)
        {
            string entityName = BentitySpec.Get<WorkflowBentitySpec>(runningContext).EntityName;
            return BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, entityName);
        }
    }
}
