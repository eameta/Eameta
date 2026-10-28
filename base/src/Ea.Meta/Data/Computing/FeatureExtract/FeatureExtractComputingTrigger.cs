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
using System.Linq;
using System.Text;
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Expressive;

namespace Ea.Data.Computing.FeatureExtract
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class FeatureExtractComputingTrigger : AbstractDataTrigger
    {
        private readonly FeatureExtractComputing computing;
        private readonly JoinEntityFieldBits listenFieldBits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataStatus"></param>
        /// <param name="computing"></param>
        /// <param name="listenFieldBits"></param>
        public FeatureExtractComputingTrigger(Comb id, DataStatus dataStatus, FeatureExtractComputing computing, JoinEntityFieldBits listenFieldBits)
            : base(id, (listenFieldBits == null ? computing.SourceEntityName: listenFieldBits.Entity.Name), dataStatus, listenFieldBits?.Bits, DataTriggerStage.After)
        {
            this.computing = computing;
            this.listenFieldBits = listenFieldBits;
            SourceMetaModel = computing;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return computing.GetDesigningDisplayName(runningContext) ?? base.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="comments"></param>
        protected override void AddDesigningComment(IRunningContext runningContext, List<string> comments)
        {
            base.AddDesigningComment(runningContext, comments);

            if (listenFieldBits != null)
            {
                comments.Add(string.Format("侦听字段：{0}", CUtil.Join(listenFieldBits.Bits.GetFieldNames(), Formatter.COMMA_SPACE)));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="listened"></param>
        protected override void Trigger(IRunningContext runningContext, Edata listened)
        {
            DataKey sourceKey;
            if (listened.EntityName == computing.SourceEntityName)
            {
                sourceKey = listened.DataKey;
            }
            else
            {
                sourceKey = listenFieldBits.JoinSequence.Reverse().GetDataKey(runningContext, listened);
            }

            FeatureExtractComputingCommand command = new(computing, sourceKey);
            command.Identity = $"{computing.Id}-{sourceKey}";

            if (!runningContext.IsExecuted(command.Identity))
            {
                ICommand root = runningContext.GetRootExecuting();
                if (root != null)
                {
                    // 加入根命令的后继命令中
                    root.AddSubsequence(command);
                }
                else
                {
                    // 没有根命令则直接执行
                    runningContext.Execute(command);
                }
            }
        }
    }
}
