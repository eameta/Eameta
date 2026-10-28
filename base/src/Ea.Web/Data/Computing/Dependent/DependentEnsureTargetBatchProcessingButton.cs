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

using Ea.Batch;
using Ea.Data;
using Ea.Data.Computing;
using Ea.Data.Computing.Dependent;
using Ea.Data.Computing.NumericOffset;
using Ea.Json;
using Ea.Web.Batch;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Computing.Dependent
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DependentEnsureTargetBatchProcessingButton: BatchProcessingButton<DependentEnsureTargetBatchProcessing>
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override UrlBuilder GetCreateTaskUrlBuilder()
        {
            return UrlBuilder.Create<TaskCreate>(Kernel).Add(TaskCreate.PARAM_ENTITY, EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            DependentTarget target;
            if (!Service<IBentityComputingService>().TryGetTarget<DependentTarget>(EntityName, out target))
            {
                Visible = false;
                return;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [GuidAttribute("6b1f7403-73d6-4c3c-a976-c8004f6d6d53")] //03741f6bd6733c4ca976c8004f6d6d53
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        internal sealed class TaskCreate : BatchProcessingCreate
        {
            public const string PARAM_ENTITY = "entity";

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override BatchProcessingRunInfo Process()
            {
                string entityName = QueryString.Get<string>(PARAM_ENTITY);
                return DependentEnsureTargetBatchProcessing.Create(RunningContext, 50, entityName).RunInfo;
            }
        }
    }
}
