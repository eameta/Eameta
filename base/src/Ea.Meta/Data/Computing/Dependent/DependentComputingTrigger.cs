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
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Expressive;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DependentComputingTrigger : AbstractDataTrigger
    {
        private readonly DependentComputing computing;
        private readonly JoinEntityFieldBits listenFieldBits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataStatus"></param>
        /// <param name="computing"></param>
        /// <param name="listenFieldBits"></param>
        public DependentComputingTrigger(Comb id, DataStatus dataStatus, DependentComputing computing, JoinEntityFieldBits listenFieldBits)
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
            switch (listened.Status)
            {
                case DataStatus.New:
                    EnsureExistingOrNone(runningContext, computing, listened);
                    break;

                case DataStatus.Deleting:
                    EnsureDeletingOrNone(runningContext, computing, listened);
                    break;

                case DataStatus.Existing:
                    foreach(Edata source in GetSources(runningContext, listened))
                    {
                        EnsureExistingOrDeleting(runningContext, computing, source);
                    }
                    break;

                default:
                    throw new NotSupportedException();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private IEnumerable<Edata> GetSources(IRunningContext runningContext, Edata data)
        {
            if (listenFieldBits == null || listenFieldBits.JoinSequence == null || listenFieldBits.JoinSequence.IsEmpty)
            {
                return new Edata[] { data };
            }

            JoinSequence joinSequence = listenFieldBits.JoinSequence.Reverse();
            return joinSequence.Inquiry(runningContext, data, null);
        }

        /// <summary>
        /// 确保依存目标数据存在或不存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureExistingOrDeleting(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            if (computing.EvaluateSourceCondition(runningContext, source))
            {
                EnsureExisting(runningContext, computing, source);
            }
            else
            {
                EnsureDeleting(runningContext, computing, source);
            }
        }

        /// <summary>
        /// 确保依存目标数据存在或无动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureExistingOrNone(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            if (computing.EvaluateSourceCondition(runningContext, source))
            {
                EnsureExisting(runningContext, computing, source);
            }
        }

        /// <summary>
        /// 确保依存目标数据删除或无动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureDeletingOrNone(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            if (computing.EvaluateSourceCondition(runningContext, source))
            {
                EnsureDeleting(runningContext, computing, source);
            }
        }

        /// <summary>
        /// 确保依存目标数据存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureExisting(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            List<Edata> targets = computing.GetTargets(runningContext, source);
            if (targets.Count == 0)
            {
                Edata newTarget = new Edata(computing.TargetBentity.Entity);
                newTarget.SetId(Comb.NewComb());
                runningContext.EnsureDataIsland().Create(newTarget.DataKey);
                computing.TargetBentity.FillInitialValue(runningContext, newTarget);
                targets.Add(newTarget);
            }

            foreach (Edata target in targets)
            {
                if (computing.Filling != null)
                {
                    ExpressionContext expressionContext = ExpressionContext.Create(runningContext, computing.Filling.ExpressionResource);
                    expressionContext.VariableSources.Set(computing.SourceSourcePrefix, source);
                    expressionContext.VariableSources.Set(computing.TargetSourcePrefix, target);
                    computing.Filling.Fill(runningContext, expressionContext);
                }
                target.SetDataKey(computing.TargetIdCiteBfield.EntityIdCite, source.DataKey);

                if (target.IsUpdated())
                {
                    EdataCommand.Execute(runningContext, target);
                }
            }
        }

        /// <summary>
        /// 确保依存目标数据不存在（删除）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureDeleting(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            List<Edata> targets = computing.GetTargets(runningContext, source);
            if (targets.Count == 0)
            {
                return;
            }

            foreach(Edata target in targets)
            {
                EdataDeleteCommand.Execute(runningContext, target.DataKey);
            }
        }
    }
}
