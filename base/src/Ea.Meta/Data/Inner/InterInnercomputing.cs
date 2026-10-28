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

using Ea.Data.Expressive;
using Ea.Data.Filling;
using Ea.Data.Interactive;
using Ea.Data.Island;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 表内交互计算（统一封装引用字段交互计算、表交互计算）
    /// </summary>
    public sealed class InterInnercomputing: AbstractInnercomputing
    {
        private readonly AbstractIntercomputation intercomputation;

        /// <summary>
        /// 仅用于交互中场景
        /// </summary>
        public override bool InteractiveOnly => true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intercomputation"></param>
        /// <param name="dependentFields"></param>
        public InterInnercomputing(AbstractIntercomputation intercomputation, JoinEntityFieldBits dependentFields)
            : base(intercomputation.MetaPath, dependentFields, intercomputation.AffectedFields)
        {
            this.intercomputation = intercomputation;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected override void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            if (data.Status == DataStatus.Deleting)
            {
                return;
            }

            intercomputation.Execute(runningContext, data, updatedFields, FillingSettings.Default);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="fillingSettings"></param>
        public void Execute(IRunningContext runningContext, Edata data, FillingSettings fillingSettings)
        {
            if (data.Status == DataStatus.Deleting)
            {
                return;
            }

            intercomputation.Execute(runningContext, data, null, fillingSettings);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{runningContext.GetString(intercomputation.GetType())}|{intercomputation.GetDesigningDisplayName(runningContext)}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningPrompt(IRunningContext runningContext)
        {
            return intercomputation.GetDesigningPrompt(runningContext);
        }
    }
}
