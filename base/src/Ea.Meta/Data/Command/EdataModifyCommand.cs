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
using Ea.Data.Checking;
using Ea.Data.Expressive;
using Ea.Data.FileStoring;
using Ea.Data.Island;
using Ea.Data.Triggering;
using Ea.Data.Validating;

namespace Ea.Data.Command
{
    /// <summary>
    /// 修改数据保存命令
    /// </summary>
    public sealed class EdataModifyCommand : AbstractEdataCommand
    {
        bool saved;
        private readonly string[] checkVersionFieldNames;

        /// <summary>
        /// 修改数据保存命令
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合</param>
        internal EdataModifyCommand(DataKey dataKey, IEnumerable<string> checkVersionFieldNames = null) : base(dataKey)
        {
            this.checkVersionFieldNames = checkVersionFieldNames == null ? null : new List<string>(checkVersionFieldNames).ToArray();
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

            IDao dao = RunningContext.Actuator<IDao>();
            if (dao.HasForecastDeleting(DataKey))
            {
                // 当前数据已预告删除，忽略修改命令
                return;
            }

            DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(RunningContext);

            Edata data;
            if (!dataIslandBatcher.GetInquiry().TryGet(RunningContext, DataKey, true, out data))
            {
                throw new NotSupportedException($"执行{nameof(EdataModifyCommand)}前，必须将数据{DataKey}加入到{nameof(DataIslandBatcher)}中。");
            }

            if (data.Status != DataStatus.Existing)
            {
                throw new CodeException(string.Format("Data's status should be Existing ({0}), but is {1}.", data.DataKey, data.Status));
            }

            // 修改填充值
            bentity.FillOnModify(RunningContext, data);

            // 修改前触发侦听
            GetListeningSpecification().ModifyingBefores.Trigger(RunningContext, data);
            // 修改内容写入数据岛
            dataIslandBatcher.Modify(DataKey, data.ToKeyValuePairs());
            dataIslandBatcher.Commit();

            data = dataIslandBatcher.GetInquiry().Get(RunningContext, DataKey);

            // 验证
            bentity.Validate(RunningContext, data, false);
            Validate(RunningContext, data, BentityValidatingMoment.Before);

            dao.Save(data, GetCheckVersionFieldNames(entityName));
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

            GetListeningSpecification().ModifyingAfters.Trigger(RunningContext, data);

            // 验证
            Validate(RunningContext, data, BentityValidatingMoment.After);
        }

        /// <summary>
        /// 获取本次保存需要做旧值检查的字段名集合（显式指定 + 数据检查要求）
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        private IEnumerable<string> GetCheckVersionFieldNames(string entityName)
        {
            ICollection<string> requiredFieldNames = RunningContext.Service<IDataCheckRequirementService>().GetCheckVersionFieldNames(entityName);
            return MergeCheckVersionFieldNames(checkVersionFieldNames, requiredFieldNames);
        }

        /// <summary>
        /// 合并显式指定的检查字段与数据检查要求中的检查字段（去重）
        /// </summary>
        /// <param name="explicitFieldNames">显式指定的检查字段名集合</param>
        /// <param name="requiredFieldNames">数据检查要求中的检查字段名集合</param>
        /// <returns></returns>
        internal static IEnumerable<string> MergeCheckVersionFieldNames(IEnumerable<string> explicitFieldNames, IEnumerable<string> requiredFieldNames)
        {
            if (requiredFieldNames == null)
            {
                return explicitFieldNames;
            }
            if (explicitFieldNames == null)
            {
                return requiredFieldNames;
            }

            List<string> merged = new List<string>();
            foreach (string fieldName in explicitFieldNames)
            {
                if (!String.IsNullOrEmpty(fieldName) && !merged.Contains(fieldName))
                {
                    merged.Add(fieldName);
                }
            }
            foreach (string fieldName in requiredFieldNames)
            {
                if (!String.IsNullOrEmpty(fieldName) && !merged.Contains(fieldName))
                {
                    merged.Add(fieldName);
                }
            }
            return merged;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="host"></param>
        private void ProcessAttachments(Edata host)
        {
            BentityFileBentitySpec specification = Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
            EntityBiciteItem biciteItem;
            if (!specification.IsValid() || !specification.HostBfield.EntityBicite.Items.TryGet(host.EntityName, out biciteItem))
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
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合</param>
        /// <returns></returns>
        public static void Execute(IRunningContext runningContext, Edata data, IEnumerable<string> checkVersionFieldNames = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);
            if (DataIslandBatcher.Has(runningContext))
            {
                DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(runningContext);
                dataIslandBatcher.Modify(data.DataKey, data.Diff());
                runningContext.Execute(new EdataModifyCommand(data.DataKey, checkVersionFieldNames));
            }
            else
            {
                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenConvert(runningContext, false))
                {
                    dataIslandBatcher.Modify(data.DataKey, data.Diff());
                    runningContext.Execute(new EdataModifyCommand(data.DataKey, checkVersionFieldNames));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合</param>
        /// <returns></returns>
        public static void Execute(IRunningContext runningContext, DataKey dataKey, IEnumerable<string> checkVersionFieldNames = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(dataKey), dataKey);
            if (DataIslandBatcher.Has(runningContext))
            {
                runningContext.Execute(new EdataModifyCommand(dataKey, checkVersionFieldNames));
            }
            else
            {
                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenConvert(runningContext, false))
                {
                    runningContext.Execute(new EdataModifyCommand(dataKey, checkVersionFieldNames));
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
        private sealed class WrapCommand : AbstractCommand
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
                EdataModifyCommand.Execute(RunningContext, data);
            }
        }
    }
}
