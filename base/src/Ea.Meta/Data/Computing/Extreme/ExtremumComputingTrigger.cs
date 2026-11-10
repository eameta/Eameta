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

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ExtremumComputingTrigger : AbstractDataTrigger
    {
        private readonly ExtremumComputing computing;
        private readonly JoinEntityFieldBits listenFieldBits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataStatus"></param>
        /// <param name="computing"></param>
        /// <param name="listenFieldBits"></param>
        public ExtremumComputingTrigger(Comb id, DataStatus dataStatus, ExtremumComputing computing, JoinEntityFieldBits listenFieldBits)
            : base(id, (listenFieldBits == null ? computing.SourceEntityName : listenFieldBits.Entity.Name), dataStatus, listenFieldBits?.Bits, DataTriggerStage.After)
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
                    ProcessModify(runningContext, listened.GetOriginal(), listened, targets);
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
            // 由于是新增的情况，所以也不存在上次极值问题，所以直接返回即可
            if (!computing.EvaluateSourceCondition(runningContext, source))
            {
                return;
            }

            // 载入符合条件的目标数据
            targets.AddToAfters(computing.GetTargets(runningContext, source));

            // 找不到目标时调用目标缺失处理
            if (targets.AfterCount == 0)
            {
                // 如果目标缺失处理返回假，表明没有目标，且不需要继续处理
                if (!ProcessMissingTarget(runningContext, source, targets))
                {
                    return;
                }
            }
            AddExtremum(runningContext, source, EvaluateCurrents(runningContext, source), targets.GetAfters());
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
            targets.AddToBefores(computing.GetTargets(runningContext, source));

            // 找不到目标时需要进行处理
            if (targets.BeforeCount == 0)
            {
                // 注意：这里应特殊处理自身极值的情况，
                if (computing.TargetEntityName == source.EntityName)
                {
                    // 如果当前极值目标就是正在删除的数据，则无需进行极值计算，直接返回即可。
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

            DeleteExtremum(runningContext, source, EvaluateCurrents(runningContext, source), targets.GetBefores());
        }

        #endregion

        #region 修改

        /// <summary>
        /// 处理修改的情况
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceOriginal">修改前的数据</param>
        /// <param name="source">修改后的数据</param>
        /// <param name="targets"></param>
        private void ProcessModify(IRunningContext runningContext, Edata sourceOriginal, Edata source, Targets targets)
        {
            // 修改前的数据是否符合侦听条件
            if (computing.EvaluateSourceCondition(runningContext, sourceOriginal))
            {
                // 加载入所有符合修改前条件的目标数据
                targets.AddToBefores(computing.GetTargets(runningContext, sourceOriginal));
            }

            // 修改后的数据是否符合侦听条件
            if (computing.EvaluateSourceCondition(runningContext, source))
            {
                targets.AddToAfters(computing.GetTargets(runningContext, source));
                if (targets.AfterCount == 0)
                {
                    // 目标缺失处理
                    ProcessMissingTarget(runningContext, source, targets);
                }
            }

            // 仅修改前影响的数据处理为删除
            ICollection<Edata> beforesWithoutAfters = targets.GetBeforesWithoutAfters();
            if (beforesWithoutAfters.Count > 0)
            {
                DeleteExtremum(runningContext, sourceOriginal, EvaluateCurrents(runningContext, sourceOriginal), beforesWithoutAfters);
            }

            // 修改前和修改后都影响的数据处理为差异
            // 差异分三种情况：
            // 增大：原值是否等于目标值？最大值时处理为新增；最小值时处理为删除后新增
            // 不变：不做任何处理
            // 减小：原值是否等于目标值？最大值时处理为删除后新增；最小值时处理为新增
            ICollection<Edata> beforesAndAfters = targets.GetBeforesAndAfters();
            if (beforesAndAfters.Count > 0)
            {
                ModifyExtremum(runningContext, sourceOriginal, source, EvaluateCurrents(runningContext, sourceOriginal), EvaluateCurrents(runningContext, source), beforesAndAfters);
            }

            // 仅修改后影响的数据处理为新增
            ICollection<Edata> aftersWithoutBefores = targets.GetAftersWithoutBefores();
            if (aftersWithoutBefores.Count > 0)
            {
                AddExtremum(runningContext, source, EvaluateCurrents(runningContext, source), aftersWithoutBefores);
            }
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        private Dictionary<string, object> EvaluateCurrents(IRunningContext runningContext, Edata source)
        {
            Dictionary<string, object> currents = new Dictionary<string, object>();
            foreach (ExtremumItem item in computing.Items)
            {
                object value = item.EvaluateValue(runningContext, source);
                currents.Add(item.TargetBfield.EntityFieldName, value);
            }
            return currents;
        }

        #region 新增现值后，比较目标值与现值，取要求的极值

        /// <summary>
        /// 新增现值后，比较目标值与现值，取要求的极值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source">当前来源数据（成为新的极值来源数据时用于补充装填）</param>
        /// <param name="values"></param>
        /// <param name="targets"></param>
        private void AddExtremum(IRunningContext runningContext, Edata source, Dictionary<string, object> values, ICollection<Edata> targets)
        {
            foreach (ExtremumItem item in computing.Items)
            {
                string targetItemName = item.TargetBfield.EntityFieldName;
                // 注意：这里使用目标实体项名来获取值，而不是用当前目标实体项名
                object value = values[item.TargetBfield.EntityFieldName];
                // 配了补充装填时，极值相等也以后到的记录为准
                bool hasFilling = !item.Filling.IsEmpty;
                foreach (Edata target in targets)
                {
                    object targetValue = target[targetItemName];
                    if (item.TargetBfield.IsDateTimeBfield())
                    {
                        // 日期时间比较
                        DateTime targetValueD = (DateTime)targetValue;
                        DateTime valueD = (DateTime)value;
                        if (IsExtremum(item.Direction, valueD.CompareTo(targetValueD), hasFilling))
                        {
                            target[targetItemName] = Convert.ChangeType(valueD, target.Entity.Fields[targetItemName].DataType.NetType);
                            FillByExtremumSource(runningContext, item, source, target, hasFilling);
                        }
                    }
                    else
                    {
                        // 数值比较
                        Decimal currentD = Convert.ToDecimal(targetValue);
                        Decimal valueD = Convert.ToDecimal(value);
                        if (IsExtremum(item.Direction, valueD.CompareTo(currentD), hasFilling))
                        {
                            target[targetItemName] = Convert.ChangeType(valueD, target.Entity.Fields[targetItemName].DataType.NetType);
                            FillByExtremumSource(runningContext, item, source, target, hasFilling);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 补充装填（当前来源数据成为极值来源数据时，用它装填目标数据的其它字段）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="item"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <param name="hasFilling"></param>
        private void FillByExtremumSource(IRunningContext runningContext, ExtremumItem item, Edata source, Edata target, bool hasFilling)
        {
            if (!hasFilling)
            {
                return;
            }
            computing.FillByExtremumSource(runningContext, item, source, target);
        }

        /// <summary>
        /// 判断现值是否成为新的极值
        /// </summary>
        /// <param name="direction">极值方向（真=最大值、假=最小值）</param>
        /// <param name="compare">现值与目标值的比较结果（大于0表示现值大）</param>
        /// <param name="acceptEqual">极值相等时是否也视为新的极值（后到先得）</param>
        /// <returns></returns>
        private static bool IsExtremum(bool direction, int compare, bool acceptEqual)
        {
            if (direction)
            {
                return compare > 0 || (acceptEqual && compare == 0);
            }
            return compare < 0 || (acceptEqual && compare == 0);
        }

        /// <summary>
        /// 判断两个极值是否相等
        /// </summary>
        /// <param name="item"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        private static bool IsSameValue(ExtremumItem item, object left, object right)
        {
            if (left == null || right == null)
            {
                return left == right;
            }

            if (item.TargetBfield.IsDateTimeBfield())
            {
                return left is DateTime leftDateTime && right is DateTime rightDateTime && leftDateTime == rightDateTime;
            }

            try
            {
                return Convert.ToDecimal(left) == Convert.ToDecimal(right);
            }
            catch (Exception)
            {
                return Equals(left, right);
            }
        }

        #endregion

        #region 删除现值后，比较目标值与现值，可能需要重新计算极值

        /// <summary>
        /// 删除现值后，比较目标值与现值，可能需要重新计算极值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="values"></param>
        /// <param name="targets"></param>
        private void DeleteExtremum(IRunningContext runningContext, Edata source, Dictionary<string, object> values, ICollection<Edata> targets)
        {
            foreach (Edata target in targets)
            {
                foreach (ExtremumItem item in computing.Items)
                {
                    string targetItemName = item.TargetBfield.EntityFieldName;
                    // 注意：这里使用目标实体项名来获取值，而不是用当前目标实体项名
                    object value = values[targetItemName];
                    object targetValue = target[targetItemName];
                    if (item.TargetBfield.IsDateTimeBfield())
                    {
                        // 日期时间比较
                        DateTime targetValueD = (DateTime)targetValue;
                        DateTime valueD = (DateTime)value;
                        // 目标极值可能来自于当前待删除数据时，需要排除当前待删除数据后重新计算极值
                        if (targetValueD == valueD)
                        {
                            computing.Recompute(runningContext, target, source.Id);
                            break;
                        }
                    }
                    else
                    {
                        // 数值比较
                        decimal targetValueD = Convert.ToDecimal(targetValue);
                        decimal valueD = Convert.ToDecimal(value);
                        // 目标极值可能来自于当前待删除数据时，需要排除当前待删除数据后重新计算极值
                        if (targetValueD == valueD)
                        {
                            computing.Recompute(runningContext, target, source.Id);
                            break;
                        }
                    }
                }
            }
        }

        #endregion

        #region 修改现值后，比较目标值、原值与现值，可能需要重新计算极值

        /// <summary>
        /// 删除现值后，比较目标值与现值，可能需要重新计算极值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceOrginal"></param>
        /// <param name="source"></param>
        /// <param name="originalValues"></param>
        /// <param name="values"></param>
        /// <param name="targets"></param>
        private void ModifyExtremum(IRunningContext runningContext, Edata sourceOrginal, Edata source, Dictionary<string, object> originalValues, Dictionary<string, object> values, ICollection<Edata> targets)
        {
            foreach (Edata target in targets)
            {
                bool needRecomputing = false;
                foreach (ExtremumItem item in computing.Items)
                {
                    string targetItemName = item.TargetBfield.EntityFieldName;
                    // 注意：这里使用目标实体项名来获取值，而不是用当前目标实体项名
                    object originalValue = originalValues[targetItemName];
                    object value = values[targetItemName];
                    bool hasFilling = !item.Filling.IsEmpty;
                    if (Equals(originalValue, value))
                    {
                        // 原值与现值相等：极值字段不变，但当前数据可能就是极值来源数据，
                        // 其装填字段（如业务员、订单Id）可能已被修改，需要重新装填
                        if (hasFilling && IsSameValue(item, target[targetItemName], value))
                        {
                            computing.FillByExtremumSource(runningContext, item, source, target);
                        }
                        continue;
                    }

                    object targetValue = target[targetItemName];
                    if (item.TargetBfield.IsDateTimeBfield())
                    {
                        // 日期时间比较
                        DateTime targetValueD = (DateTime)targetValue;
                        DateTime originalValueD = (DateTime)originalValue;
                        // 目标极值可能来自于当前待删除数据时，需要排除当前待删除数据后重新计算极值
                        if (targetValueD == originalValueD)
                        {
                            // 需要重算本数据
                            needRecomputing = true;
                            break;
                        }
                        else
                        {
                            // 不需要重算时
                            DateTime valueD = (DateTime)value;
                            if (IsExtremum(item.Direction, valueD.CompareTo(targetValueD), hasFilling))
                            {
                                target[targetItemName] = valueD;
                                FillByExtremumSource(runningContext, item, source, target, hasFilling);
                            }
                        }
                    }
                    else
                    {
                        // 数值比较
                        decimal targetValueD = Convert.ToDecimal(targetValue);
                        decimal originalValueD = Convert.ToDecimal(originalValue);
                        // 目标极值可能来自于当前待删除数据时，需要排除当前待删除数据后重新计算极值
                        if (targetValueD == originalValueD)
                        {
                            // 需要重算本数据
                            needRecomputing = true;
                            break;
                        }
                        else
                        {
                            // 不需要重算时
                            decimal valueD = Convert.ToDecimal(value);
                            if (IsExtremum(item.Direction, valueD.CompareTo(targetValueD), hasFilling))
                            {
                                target[targetItemName] = valueD;
                                FillByExtremumSource(runningContext, item, source, target, hasFilling);
                            }
                        }
                    }
                }

                if (needRecomputing)
                {
                    // 重算
                    computing.Recompute(runningContext, target, sourceOrginal.Id);
                    // 在重算结果的基础上，比较目标值与现值，加上现值（即修改后的值）
                    foreach (ExtremumItem item in computing.Items)
                    {
                        string targetItemName = item.TargetBfield.EntityFieldName;
                        // 注意：这里使用目标实体项名来获取值，而不是用当前目标实体项名
                        object value = values[targetItemName];
                        object targetValue = target[targetItemName];
                        bool hasFilling = !item.Filling.IsEmpty;
                        if (item.TargetBfield.IsDateTimeBfield())
                        {
                            // 日期时间比较
                            DateTime valueD = (DateTime)value;
                            DateTime targetValueD = (DateTime)targetValue;
                            // 重算值与现值取极值（配了补充装填时相等也以后到的现值为准）
                            if (IsExtremum(item.Direction, valueD.CompareTo(targetValueD), hasFilling))
                            {
                                target[targetItemName] = Convert.ChangeType(valueD, target.Entity.Fields[targetItemName].DataType.NetType);
                                FillByExtremumSource(runningContext, item, source, target, hasFilling);
                            }
                        }
                        else
                        {
                            // 数值比较
                            Decimal valueD = Convert.ToDecimal(value);
                            Decimal targetValueD = Convert.ToDecimal(targetValue);
                            // 重算值与现值取极值（配了补充装填时相等也以后到的现值为准）
                            if (IsExtremum(item.Direction, valueD.CompareTo(targetValueD), hasFilling))
                            {
                                target[targetItemName] = Convert.ChangeType(valueD, target.Entity.Fields[targetItemName].DataType.NetType);
                                FillByExtremumSource(runningContext, item, source, target, hasFilling);
                            }
                        }
                    }
                }
            }
        }

        #endregion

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
            if ( computing.MissingTargetTreatment == ExtremumMissingTargetTreatment.Ignore )
            {
                return false;
            }

            // 中断
            if (computing.MissingTargetTreatment == ExtremumMissingTargetTreatment.Abort)
            {
                // 找不到极值目标
                throw new EaException("找不到极值目标数据。");
            }

            // 自动添加
            Edata target = new Edata(computing.TargetBentity.Entity);
            target.SetId(Comb.NewComb());
            computing.TargetBentity.FillInitialValue(runningContext, target);

            computing.FillTarget(runningContext, source, target);
            EdataAddCommand.Execute(runningContext, target);

            targets.AddToAfters(computing.GetTargets(runningContext, source));
            if ( targets.AfterCount == 0 )
            {
                // 自动添加极值目标失败，添加后仍然找不到极值目标
                throw new EaException( "自动添加极值目标失败，添加后仍然找不到极值目标。" );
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
            private readonly Dictionary<Comb, Edata> befores = new Dictionary<Comb, Edata>();
            private readonly Dictionary<Comb, Edata> afters = new Dictionary<Comb, Edata>();
            private readonly Dictionary<Comb, Edata> ba = new Dictionary<Comb, Edata>();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="enumerable"></param>
            public void AddToBefores(IEnumerable<Edata> enumerable)
            {
                foreach (Edata data in enumerable)
                {
                    befores.Add(data.Id, data);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public int BeforeCount
            {
                get => befores.Count;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public ICollection<Edata> GetBefores()
            {
                return befores.Values;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="enumerable"></param>
            public void AddToAfters(IEnumerable<Edata> enumerable)
            {
                foreach (Edata data in enumerable)
                {
                    Edata existed;
                    if (befores.TryGetValue(data.Id, out existed))
                    {
                        ba.Add(existed.Id, existed);
                        afters.Add(existed.Id, existed);
                    }
                    else
                    {
                        afters.Add(data.Id, data);
                    }
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public int AfterCount
            {
                get => afters.Count;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public ICollection<Edata> GetAfters()
            {
                return afters.Values;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public ICollection<Edata> GetBeforesWithoutAfters()
            {
                if (ba.Count == 0)
                {
                    return befores.Values;
                }

                List<Edata> results = new List<Edata>(befores.Count);
                foreach(Edata data in befores.Values)
                {
                    if (!ba.ContainsKey(data.Id))
                    {
                        results.Add(data);
                    }
                }
                return results;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public ICollection<Edata> GetAftersWithoutBefores()
            {
                if (ba.Count == 0)
                {
                    return afters.Values;
                }

                List<Edata> results = new List<Edata>(afters.Count);
                foreach (Edata data in afters.Values)
                {
                    if (!ba.ContainsKey(data.Id))
                    {
                        results.Add(data);
                    }
                }
                return results;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public ICollection<Edata> GetBeforesAndAfters()
            {
                return ba.Values;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            public void Save(IRunningContext runningContext)
            {
                foreach (Edata data in befores.Values)
                {
                    if (!ba.ContainsKey(data.Id))
                    {
                        EdataCommand.Execute(runningContext, data);
                    }
                }

                foreach (Edata data in ba.Values)
                {
                    EdataCommand.Execute(runningContext, data);
                }

                foreach (Edata data in afters.Values)
                {
                    if (!ba.ContainsKey(data.Id) && !befores.ContainsKey(data.Id))
                    {
                        EdataCommand.Execute(runningContext, data);
                    }
                }
            }
        }

        #endregion
    }
}
