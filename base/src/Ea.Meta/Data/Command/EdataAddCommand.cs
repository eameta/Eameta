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
            if (!dataIslandBatcher.GetInquiry().TryGetForNew(RunningContext, DataKey, out data))
            {
                throw new NotSupportedException($"执行{nameof(EdataAddCommand)}前，必须将数据{DataKey}加入到{nameof(DataIslandBatcher)}中。");
            }

            // 新增填充值
            bentity.FillOnAdd(RunningContext, data);

            // 重新获取装填后的数据
            data = new DataIslandInquiry(RunningContext).Get(RunningContext, DataKey);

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
