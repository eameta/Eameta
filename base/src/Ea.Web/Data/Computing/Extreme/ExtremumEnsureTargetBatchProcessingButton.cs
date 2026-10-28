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
using Ea.Data.Computing.Extreme;
using Ea.Json;
using Ea.Web.Batch;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Computing.Extreme
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExtremumEnsureTargetBatchProcessingButton: BatchProcessingButton<ExtremumEnsureTargeBatchProcessing>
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
        [GuidAttribute("0e797e03-9fe5-48d5-b6e3-eee2c4d36502")] //037e790ee59fd548b6e3eee2c4d36502
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        internal sealed class TaskCreate : BatchProcessingCreate
        {
            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_ENTITY = "entity";

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override BatchProcessingRunInfo Process()
            {
                string entityName = QueryString.Get<string>(PARAM_ENTITY);
                return ExtremumEnsureTargeBatchProcessing.Create(RunningContext, 1, entityName).RunInfo;
            }
        }
    }
}
