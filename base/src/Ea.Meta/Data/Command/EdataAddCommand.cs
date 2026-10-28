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
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Ea.Data.Expressive;
using Ea.Data.FileStoring;
using Ea.Data.Inner;
using Ea.Data.Island;
using Ea.Data.Triggering;
using Ea.Data.Validating;

namespace Ea.Data.Command
{
    /// <summary>
    /// 新增数据保存命令
    /// </summary>
    public sealed class EdataAddCommand : AbstractEdataCommand
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        bool saved;

        /// <summary>
        /// 新增数据保存命令
        /// </summary>
        /// <param name="dataKey"></param>
        internal EdataAddCommand(DataKey dataKey) : base(dataKey)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            Bentity bentity = Service<IBentityService>().Get(DataKey.EntitySn);
            Entity entity = bentity.Entity;
            string entityName = entity.Name;

            if (IsReadOnly(bentity))
            {
                // 只读时忽略
                return;
            }

            DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(RunningContext);

            Edata data;
            bool isNew;
            try
            {
                isNew = dataIslandBatcher.GetInquiry().TryGetForNew(RunningContext, DataKey, out data);
            }
            catch (DataIslandException)
            {
                // 岛中已有该行但状态已非 New：可能本次保存流程中已成功新增过该行
                // （dao.Save 成功后 SetSaved(true) 使 DataStatus 计算为 Existing），
                // 后被再次以新增语义路由到此命令。若数据库中已存在则幂等跳过，避免重复保存。
                if (RunningContext.Actuator<IDao>().TryLoad(DataKey, out _))
                {
                    return;
                }
                throw;
            }

            if (!isNew)
            {
                throw new NotSupportedException($"执行{nameof(EdataAddCommand)}前，必须将数据{DataKey}加入到{nameof(DataIslandBatcher)}中。");
            }

            // 新增填充值
            bentity.FillOnAdd(RunningContext, data);

            // 重新获取装填后的数据
            data = new DataIslandInquiry(RunningContext).Get(RunningContext, DataKey);

            // 子表行新增：顺序数字段从未显式设置时，自动按主表下已有最大顺序数 + 1 装填
            // （该主表下第一条新增为 1，第二条为 2，依次类推；显式填写过的一律不动）
            EnsureChildOrdinalOnAdd(bentity, data);

            // 触发新增前侦听
            GetListeningSpecification().AddingBefores.Trigger(RunningContext, data);
            // 修改内容写入数据岛
            dataIslandBatcher.Modify(DataKey, data.ToKeyValuePairs());
            dataIslandBatcher.Commit();

            data = dataIslandBatcher.GetInquiry().Get(RunningContext, DataKey);

            // 验证
            bentity.Validate(RunningContext, data, false);
            Validate(RunningContext, data, BentityValidatingMoment.Before);

            RunningContext.Actuator<IDao>().Save(data);
            RunningContext.GetDataIsland().SetSaved(data.DataKey, true);

            saved = true;

            // 处理附件
            if (BentityFileBentitySpec.HasFileBfield(bentity))
            {
                ProcessAttachments(data);
            }

            // 处理子表
            foreach (EntityChild child in entity.Children)
            {
                ICollection<Edata> relationDataLists = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, data.DataKey, child.NegativeJoinSequence);
                ExecuteCommands(relationDataLists);
            }

            GetListeningSpecification().AddingAfters.Trigger(RunningContext, data);

            // 验证
            Validate(RunningContext, data, BentityValidatingMoment.After);
        }

        /// <summary>
        /// 子表行新增时的顺序数装填：实体关系 EntityChild.OrdinalFieldName 配置了顺序字段，
        /// 且新增数据未显式提供有效顺序数时，按主表下已有最大顺序数 + 1 装填
        /// （该主表下第一条新增为 1，第二条为 2，依次类推）。显式填写过的一律保持不动。
        /// </summary>
        /// <param name="bentity"></param>
        /// <param name="data"></param>
        private void EnsureChildOrdinalOnAdd(Bentity bentity, Edata data)
        {
            if (!bentity.IsChild)
            {
                return;
            }

            AbstractChildBfield childBfield = bentity.GetChildBfield();
            if (childBfield == null)
            {
                Logger.Warn($"新增子表数据({DataKey})未能定位到其 AbstractChildBfield 配置,跳过顺序数自动装填。");
                return;
            }

            // 顺序字段配置于实体关系 EntityChild.OrdinalFieldName（子表实体顺序字段的实体字段）
            if (childBfield.EntityChild.OrdinalField == null)
            {
                // 未配置顺序字段属正常情况
                return;
            }

            // 顺序数从 1 开始，0/null/空字符串均视为未填写（页面空输入提交 0 也应自动装填）；
            // 前端插入到首行之前取 0 与首值的中间值（如 0.5），不会产生 0
            string ordinalFieldName = childBfield.EntityChild.OrdinalFieldName;
            if (data.IsFieldSet(ordinalFieldName) && !EdataReorder.IsEmptyOrdinal(data[ordinalFieldName]))
            {
                return;
            }

            // 主表外键缺失（游离数据）无法确定所属分组，不装填
            Comb hostId = data.GetComb(childBfield.HostIdFieldName);
            if (hostId.IsEmpty)
            {
                Logger.Warn($"新增子表数据({DataKey})主表外键字段({childBfield.HostIdFieldName})为空,无法确定顺序数分组,跳过自动装填。");
                return;
            }

            object appended = childBfield.GetAppendedOrdinal(RunningContext, hostId);
            if (appended == null)
            {
                Logger.Warn($"新增子表数据({DataKey})配置的顺序字段({ordinalFieldName})在子表中不存在,跳过自动装填。");
                return;
            }

            data[ordinalFieldName] = appended;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="host"></param>
        private void ProcessAttachments(Edata host)
        {
            BentityFileBentitySpec specification;
            EntityBiciteItem biciteItem;
            if (!BentitySpec.TryGetValid(RunningContext, out specification) || !specification.HostBfield.EntityBicite.Items.TryGet(host.EntityName, out biciteItem))
            {
                return;
            }

            ICollection<Edata> attachments = new DataIslandInquiry(RunningContext).GetJoinings(RunningContext, host.DataKey, JoinSegment.Negative(biciteItem).ToSequence());
            ExecuteCommands(attachments);
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Undo()
        {
            base.Undo();
            if (saved)
            {
                RunningContext.GetDataIsland().SetSaved(DataKey, false);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public static void Execute(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);
            if (DataIslandBatcher.Has(runningContext))
            {
                DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(runningContext);
                dataIslandBatcher.CreateOrModify(data.DataKey, data.ToKeyValuePairs());
                runningContext.Execute(new EdataAddCommand(data.DataKey));
            }
            else
            {
                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenConvert(runningContext, false))
                {
                    dataIslandBatcher.CreateOrModify(data.DataKey, data.ToKeyValuePairs());
                    runningContext.Execute(new EdataAddCommand(data.DataKey));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ICommand Wrap(IRunningContext runningContext, Edata data)
        {
            return new WrapCommand(data);
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class WrapCommand: AbstractCommand
        {
            readonly Edata data;

            public WrapCommand(Edata data)
            {
                this.data = data;
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Execute()
            {
                EdataAddCommand.Execute(RunningContext, data);
            }
        }
    }
}
