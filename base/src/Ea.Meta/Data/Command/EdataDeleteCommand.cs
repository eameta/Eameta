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
using System.Data;
using Ea.Data.Citing;
using Ea.Data.Island;
using Ea.Data.Triggering;
using Ea.Data.Validating;

namespace Ea.Data.Command
{
    /// <summary>
    /// 删除数据命令
    /// </summary>
    public sealed class EdataDeleteCommand: AbstractEdataCommand
    {
        private bool saved;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        private EdataDeleteCommand(DataKey dataKey): base(dataKey)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            Entity entity = Service<IEntityService>().Get(DataKey.EntitySn);
            string entityName = entity.Name;
            Bentity bentity = Service<IBentityService>().Get(entityName);

            if (IsReadOnly(bentity))
            {
                // 只读时忽略
                return;
            }

            DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(RunningContext);

            Edata data;
            if (!dataIslandBatcher.GetInquiry().TryGet(RunningContext, DataKey, false, out data))
            {
                throw new NotSupportedException($"执行{nameof(EdataDeleteCommand)}前，必须将数据{DataKey}加入到{nameof(DataIslandBatcher)}中。");
            }

            dataIslandBatcher.Commit();
            Validate(RunningContext, data, BentityValidatingMoment.Before);

            IDao dao = RunningContext.Actuator<IDao>();
            dao.ForecastDeleting(DataKey);
            try
            {
                // 先进行删除检测，否则如果等到其它触发器触发之后再进行检测，效率太低。
                // 之后在Dao执行时还会进行一次检测，这是为了确保两次检测之间没有产生新的关联数据。
                CiteDependantManager cdm = Service<IBentityService>().Configurator.CiteDependants;
                cdm.OnDeleting(dao, data);

                GetListeningSpecification().DeletingBefores.Trigger(RunningContext, data);
                // 再次进行删除检测
                cdm.OnDeleting(dao, data);

                dao.Save(data);
            }
            finally
            {
                dao.UnforecastDeleting(DataKey);
            }

            RunningContext.GetDataIsland().SetSaved(data.DataKey, true);
            saved = true;

            GetListeningSpecification().DeletingAfters.Trigger(RunningContext, data);

            // 验证
            Validate(RunningContext, data, BentityValidatingMoment.After);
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
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public static void Execute(IRunningContext runningContext, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            if (DataIslandBatcher.Has(runningContext))
            {
                DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(runningContext);
                if (dataIslandBatcher.GetInquiry().TryGet(runningContext, dataKey, true, out Edata data))
                {
                    dataIslandBatcher.Delete(dataKey, data.ToKeyValuePairs());
                    runningContext.Execute(new EdataDeleteCommand(dataKey));
                }
            }
            else
            {
                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenConvert(runningContext, false))
                {
                    if (dataIslandBatcher.GetInquiry().TryGet(runningContext, dataKey, true, out Edata data))
                    {
                        dataIslandBatcher.Delete(dataKey, data.ToKeyValuePairs());
                        runningContext.Execute(new EdataDeleteCommand(dataKey));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public static ICommand Wrap(IRunningContext runningContext, DataKey dataKey)
        {
            return new WrapCommand(dataKey);
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class WrapCommand : AbstractCommand
        {
            readonly DataKey dataKey;

            public WrapCommand(DataKey dataKey)
            {
                this.dataKey = dataKey;
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Execute()
            {
                EdataDeleteCommand.Execute(RunningContext, dataKey);
            }
        }

    }
}
