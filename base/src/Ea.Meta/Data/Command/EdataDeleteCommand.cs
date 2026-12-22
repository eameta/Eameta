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
using Ea.Data.Checking;
using Ea.Data.Citing;
using Ea.Data.Island;
using Ea.Data.Triggering;
using Ea.Data.Validating;
using Ea.Properties;

namespace Ea.Data.Command
{
    /// <summary>
    /// 删除数据命令
    /// </summary>
    public sealed class EdataDeleteCommand: AbstractEdataCommand
    {
        private bool saved;
        private int rowsAffected;

        /// <summary>
        /// 删除影响记录数
        /// </summary>
        public int RowsAffected
        {
            get { return rowsAffected; }
        }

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

                // 记录删除影响记录数，并按数据检查要求决定是否校验；
                // 同时把来源修改检查字段集作为删除时的旧值比较条件，防止并发修改后仍按旧值退账。
                var checkVersionFieldNames = RunningContext.Service<IDataCheckRequirementService>().GetCheckVersionFieldNames(entityName);
                rowsAffected = dao.Save(data, checkVersionFieldNames.Count == 0 ? null : checkVersionFieldNames);
                if (RunningContext.Service<IDataCheckRequirementService>().IsDeleteRowsCheckRequired(entityName)
                    && rowsAffected != 1)
                {
                    throw new ValidatingException(Formatter.String(Resources.Ex_Ea_Data_Command_EdataDeleteCommand_Conflict, entityName, DataKey.Id));
                }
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
        /// <returns>影响记录数</returns>
        public static int Execute(IRunningContext runningContext, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            if (DataIslandBatcher.Has(runningContext))
            {
                DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(runningContext);
                if (dataIslandBatcher.GetInquiry().TryGet(runningContext, dataKey, true, out Edata data))
                {
                    dataIslandBatcher.Delete(dataKey, data.ToKeyValuePairs());
                    EdataDeleteCommand command = new EdataDeleteCommand(dataKey);
                    runningContext.Execute(command);
                    return command.RowsAffected;
                }
                return 0;
            }
            else
            {
                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenConvert(runningContext, false))
                {
                    if (dataIslandBatcher.GetInquiry().TryGet(runningContext, dataKey, true, out Edata data))
                    {
                        dataIslandBatcher.Delete(dataKey, data.ToKeyValuePairs());
                        EdataDeleteCommand command = new EdataDeleteCommand(dataKey);
                        runningContext.Execute(command);
                        return command.RowsAffected;
                    }
                    return 0;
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
