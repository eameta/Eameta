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

using Ea.Data.Triggering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityScalarTrigger : AbstractDataTrigger
    {
        readonly BentityScalar bentityScalar;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentityScalar"></param>
        /// <param name="dataStatus"></param>
        /// <param name="stage"></param>
        public BentityScalarTrigger(BentityScalar bentityScalar, DataStatus dataStatus, DataTriggerStage stage)
            : base(Comb.NewComb(bentityScalar.Id, dataStatus), bentityScalar.EntityName, dataStatus, bentityScalar.ListenFields, stage)
        {
            this.bentityScalar = bentityScalar;
            SourceMetaModel = bentityScalar;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            if (bentityScalar.IsUser)
            {
                // 会话型
            }
            else
            {
                // 非会话型
            }
        }
    }
}
