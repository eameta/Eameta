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

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class NumericOffsetComputingTrigger : AbstractDataTrigger
    {
        private readonly NumericOffsetComputing computing;
        private readonly JoinEntityFieldBits listenFieldBits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataStatus"></param>
        /// <param name="computing"></param>
        /// <param name="listenFieldBits"></param>
        public NumericOffsetComputingTrigger(Comb id, DataStatus dataStatus, NumericOffsetComputing computing, JoinEntityFieldBits listenFieldBits)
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
        /// <param name="listened"></param>
        protected override void Trigger(IRunningContext runningContext, Edata listened)
        {
            Targets targets = new Targets();
            switch (listened.Status)
            {
                case DataStatus.New:
                    ProcessNew(runningContext, listened, targets);
                    break;

                case DataStatus.Deleting:
                    ProcessDelete(runningContext, listened, targets);
                    break;

                case DataStatus.Existing:
                    foreach (Edata source in GetSources(runningContext, listened))
                    {
                        ProcessModifyCurrent(runningContext, source, targets);
                    }
                    foreach (Edata source in GetSources(runningContext, listened.GetOriginal()))
                    {
                        ProcessModifyOriginal(runningContext, source, targets);
                    }
                    break;

                default:
                    throw new NotSupportedException();
            }

            // 保存所有目标
            targets.Save(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private IEnumerable<Edata> GetSources(IRunningContext runningContext, Edata data)
        {
            if (data.Entity.HasIdField && data.DataKey.IsEmpty)
            {
                return new Edata[0];
            }

            if (listenFieldBits == null || listenFieldBits.JoinSequence == null || listenFieldBits.JoinSequence.IsEmpty)
            {
                return new Edata[] { data };
            }

            JoinSequence joinSequence = listenFieldBits.JoinSequence.Reverse();
            return joinSequence.Inquiry(runningContext, data, null);
        }

        #region 分别处理增删改情况

        #region 新增

        /// <summary>
        /// 处理新增的情况
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="targets"></param>
        private void ProcessNew(IRunningContext runningContext, Edata source, Targets targets)
        {
            // 如果当前不符合侦听条件，则无需处理目标数据。
            // 由于是新增的情况，所以也不存在上次偏移问题，所以直接返回即可
            if (!computing.EvaluateSourceCondition(runningContext, source))
            {
                return;
            }

            // 载入符合条件的目标数据
            targets.AddRange(computing.GetTargets(runningContext, source));

            // 找不到目标时调用目标缺失处理
            if (!targets.HasLatest())
            {
                // 如果目标缺失处理返回假，表明没有目标，且不需要继续处理
                if (!ProcessMissingTarget(runningContext, source, targets))
                {
                    return;
                }
            }
            Offset(EvaluateOffsets(runningContext, source, false), targets.Latest);
        }

        #endregion

        #region 删除

        /// <summary>
        /// 处理删除的情况
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="targets"></param>
        private void ProcessDelete(IRunningContext runningContext, Edata source, Targets targets)
        {
            // 如果当前不符合侦听条件，则无需处理目标数据，直接返回即可
            if (!computing.EvaluateSourceCondition(runningContext, source))
            {
                return;
            }

            // 载入符合条件的目标数据
            targets.AddRange(computing.GetTargets(runningContext, source));

            // 找不到目标时需要进行处理
            if (!targets.HasLatest())
            {
                // 注意：这里应特殊处理自身偏移的情况，
                if (computing.TargetEntityName == source.EntityName)
                {
                    // 如果当前偏移目标就是正在删除的数据，则无需进行偏移，直接返回即可。
                    if (computing.IsMatch(runningContext, source, source))
                    {
                        return;
                    }
                }

                // 如果目标缺失处理返回假，表明没有目标，且不需要继续处理
                if (!ProcessMissingTarget(runningContext, source, targets))
                {
                    return;
                }
            }

            Offset(EvaluateOffsets(runningContext, source, true), targets.Latest);
        }

        #endregion

        #region 修改

        /// <summary>
        /// 处理修改的情况（修改后数据）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="targets"></param>
        private void ProcessModifyCurrent(IRunningContext runningContext, Edata source, Targets targets)
        {
            // 如果当前不符合侦听条件，则无需处理当前的目标数据
            if (!computing.EvaluateSourceCondition(runningContext, source))
            {
                return;
            }

            // 载入符合条件的目标数据
            targets.AddRange(computing.GetTargets(runningContext, source));

            if (!targets.HasLatest())
            {
                // 目标缺失处理
                if (!ProcessMissingTarget(runningContext, source, targets))
                {
                    return;
                }
            }

            if (targets.HasLatest())
            {
                Offset(EvaluateOffsets(runningContext, source, false), targets.Latest);
            }
        }

        /// <summary>
        /// 处理修改的情况（修改前数据）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="targets"></param>
        private void ProcessModifyOriginal(IRunningContext runningContext, Edata source, Targets targets)
        {
            // 如果修改前的数据符合侦听条件，则需要考虑补偿上次的偏移量
            if (!computing.EvaluateSourceCondition(runningContext, source))
            {
                return;
            }

            // 加载入所有符合修改前条件的目标数据
            targets.AddRange(computing.GetTargets(runningContext, source));
            if (targets.HasLatest())
            {
                // 找到符合修改前条件的目标数据，并一一调用偏移
                Offset(EvaluateOffsets(runningContext, source, true), targets.Latest);
            }
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="negative"></param>
        /// <returns></returns>
        private Dictionary<string, decimal> EvaluateOffsets(IRunningContext runningContext, Edata source, bool negative)
        {
            Dictionary<string, decimal> offsets = new Dictionary<string, decimal>();
            foreach (NumericOffsetItem offsetItem in computing.Items)
            {
                decimal offset = offsetItem.EvaluateOffsetValue(runningContext, source);
                offsets.Add(offsetItem.TargetBfield.EntityFieldName, negative ? -offset : offset);
            }
            return offsets;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="offsets"></param>
        /// <param name="targets"></param>
        private void Offset(Dictionary<string, decimal> offsets, IList<Edata> targets)
        {
            foreach (NumericOffsetItem offsetItem in computing.Items)
            {
                string targetItemName = offsetItem.TargetBfield.EntityFields[0].Name;

                // 注意：这里使用目标实体项名来获取值，而不是用当前目标实体项名
                decimal offset = offsets[offsetItem.TargetBfield.EntityFieldName];
                foreach (Edata target in targets)
                {
                    Decimal current = Convert.ToDecimal(target[targetItemName]);
                    Decimal result = Decimal.Add(current, offset);
                    target[targetItemName] = Convert.ChangeType(result, target.Entity.Fields[targetItemName].DataType.NetType);
                }
            }
        }

        #region 处理目标缺失

        /// <summary>
        /// 处理目标缺失
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="targets"></param>
        private bool ProcessMissingTarget(IRunningContext runningContext, Edata source, Targets targets )
        {
            // 忽略
            if ( computing.MissingTargetTreatment == NumericOffsetMissingTargetTreatment.Ignore )
            {
                return false;
            }

            // 中断
            if (computing.MissingTargetTreatment == NumericOffsetMissingTargetTreatment.Abort)
            {
                throw new EaException("找不到偏移目标。");
            }

            // 自动添加
            Edata target = new Edata(computing.TargetBentity.Entity);
            target.SetId(Comb.NewComb());
            runningContext.EnsureDataIsland().Create(target.DataKey);
            computing.TargetBentity.FillInitialValue(runningContext, target);

            computing.FillTarget(runningContext, source, target);
            EdataAddCommand.Execute(runningContext, target);

            targets.AddRange(computing.GetTargets(runningContext, source));
            if ( !targets.HasLatest() )
            {
                throw new EaException( "自动添加偏移目标失败，添加后仍然找不到偏移目标。" );
            }
            return true;
        }

        #endregion

        #region 目标数据封装

        /// <summary>
        /// 目标数据封装
        /// </summary>
        private sealed class Targets
        {
            private readonly Dictionary<Comb, Edata> dictionary = new Dictionary<Comb, Edata>();
            private readonly List<Edata> latest = new List<Edata>();

            /// <summary>
            /// 最近一次批量加入的数据
            /// </summary>
            public IList<Edata> Latest
            {
                get { return latest.AsReadOnly(); }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="enumerable"></param>
            public void AddRange(IEnumerable<Edata> enumerable)
            {
                latest.Clear();
                foreach (Edata data in enumerable)
                {
                    Edata existed;
                    if (dictionary.TryGetValue(data.DataKey.Id, out existed))
                    {
                        latest.Add(existed);
                    }
                    else
                    {
                        dictionary.Add(data.DataKey.Id, data);
                        latest.Add(data);
                    }
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public bool HasLatest()
            {
                return latest.Count > 0;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            public void Save(IRunningContext runningContext)
            {
                foreach (Edata data in dictionary.Values)
                {
                    EdataCommand.Execute(runningContext, data);
                }
            }
        }

        #endregion
    }
}
