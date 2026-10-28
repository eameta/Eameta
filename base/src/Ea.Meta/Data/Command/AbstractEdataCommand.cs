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
using Ea.Data.Island;
using Ea.Data.Triggering;
using Ea.Data.Validating;
using Ea.Expressive;

namespace Ea.Data.Command
{
    /// <summary>
    /// 数据命令
    /// </summary>
    public abstract class AbstractEdataCommand: AbstractCommand, IUndoableCommand
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractEdataCommand()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        protected AbstractEdataCommand(DataKey dataKey): this()
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            DataKey = dataKey;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey DataKey
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string CommandKey => $"{DataKey} {Identity}";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected BentityTriggersSpecification GetListeningSpecification()
        {
            return Service<IBentityTriggersSpecificationService>().GetListeningSpecification(Service<IEntityService>().Get(DataKey.EntitySn).Name);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string GetBrief()
        {
            return $"{GetType().Name} \"{Service<IEntityService>().Get(DataKey.EntitySn).Name}\"";
        }

        /// <summary>
        /// 是否为只读（只读表或者只读许可证等）
        /// </summary>
        /// <param name="bentity"></param>
        /// <returns></returns>
        protected virtual bool IsReadOnly(Bentity bentity)
        {
            return bentity.IsConstant;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void Undo()
        {
        }

        /// <summary>
        /// 根据数据状态，执行增、删、改或跳过动作
        /// </summary>
        /// <param name="collections"></param>
        protected void ExecuteCommands(ICollection<Edata> collections)
        {
            foreach(Edata data in collections)
            {
                ExecuteCommand(data);
            }
        }

        /// <summary>
        /// 根据数据状态，执行增、删、改或跳过动作
        /// </summary>
        /// <param name="data"></param>
        protected void ExecuteCommand(Edata data)
        {
            switch (data.Status)
            {
                case DataStatus.New:
                    EdataAddCommand.Execute(RunningContext, data);
                    break;

                case DataStatus.Deleting:
                    EdataDeleteCommand.Execute(RunningContext, data.DataKey);
                    break;

                default:
                    if (data.IsUpdated() || data.Entity.Children.Count > 0)
                    {
                        EdataModifyCommand.Execute(RunningContext, data);
                    }
                    break;
            }
        }

        /// <summary>
        /// 根据验证条款验证当前数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="moment"></param>
        protected static void Validate(IRunningContext runningContext, Edata data, BentityValidatingMoment moment)
        {
            ICollection<BentityValidation> bvs = BentityValidation.GetAll(runningContext, data.EntityName, data.Status, moment);
            if (bvs.Count == 0)
            {
                return;
            }

            foreach (IBentityValidation bv in bvs)
            {
                BentityValidation impl = (BentityValidation)bv;
                ExpressionContext expressionContext = ExpressionContext.Create(runningContext, impl.ExpressionResource);
                expressionContext.VariableSources.Set(impl.Current.GlobalName, data);
                expressionContext.VariableSources.Set(impl.Original.GlobalName, data.GetOriginal());

                if (bv.IsUpdated(runningContext, data))
                {
                    bv.Validate(runningContext, expressionContext, false);
                }
            }
        }
    }
}
