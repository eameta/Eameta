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

using Ea.Data;
using Ea.Json;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Operational;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Dxl
{
    /// <summary>
    /// Api操作语言
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("6a937603-7f90-4167-840d-44cac79c4178")] //0376936a907f6741840d44cac79c4178
    public class Eml
    {
        Emls follows;

        /// <summary>
        /// 
        /// </summary>
        public Eml()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="mutateOperation"></param>
        public Eml(IRunningContext runningContext, MutateOperation mutateOperation)
        {
            Operation = mutateOperation.Id;

            Data = new EmlData();
            if (mutateOperation is AddOperation)
            {
                Data.Status = DataStatus.New;
            }
            else if (mutateOperation is ModifyOperation)
            {
                Data.Status = DataStatus.Existing;
            }
            else if (mutateOperation is DeleteOperation)
            {
                Data.Status = DataStatus.Deleting;
            }

            EditOperation editOperation = mutateOperation as EditOperation;
            Data.Simulate(runningContext, mutateOperation.Bentity, editOperation?.Writables);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Emls Container
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string KeyInContainer
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Eml Parent
        {
            get { return Container?.Parent; }
        }

        /// <summary>
        /// 操作标识
        /// </summary>
        public Comb Operation
        {
            get;
            set;
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 数据
        /// </summary>
        public EmlData Data
        {
            get;
            set;
        }

        /// <summary>
        /// 后继变更集合（后继变更可以使用上级变更后数据作为先决条件或装填条件）
        /// </summary>
        public Emls Follows
        {
            get { return follows ??= new Emls() { Parent = this }; }
            set
            {
                follows = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        #region 执行

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentFullKey"></param>
        /// <param name="key"></param>
        /// <param name="expressionContext"></param>
        /// <param name="dataItemStack"></param>
        /// <returns></returns>
        internal Emr Do(IRunningContext runningContext, string parentFullKey, string key, ExpressionContext expressionContext, Stack<Emr> dataItemStack)
        {
            Emr emr = new Emr();

            BentityOperation bentityOperation = runningContext.Service<IOperationService>().Get<BentityOperation>(Operation);
            bentityOperation.Check(runningContext, false);

            AddOperation addOperation = bentityOperation as AddOperation;
            if (addOperation != null)
            {
                // 新增
                DoAdd(runningContext, emr, addOperation);
            }
            else
            {
                ModifyOperation modifyOperation = bentityOperation as ModifyOperation;
                if (modifyOperation != null)
                {
                    // 修改
                    DoModify(runningContext, emr, modifyOperation);
                }
                else
                {
                    DeleteOperation deleteOperation = bentityOperation as DeleteOperation;
                    if (deleteOperation != null)
                    {
                        // 删除
                        DoDelete(runningContext, emr, deleteOperation);
                    }
                    else
                    {
                        // 不支持的操作类型
                        throw new NotSupportedException(string.Format("Not support {0} {1}.", bentityOperation.GetType().Name, Operation));
                    }
                }
            }

            if (Follows != null && Follows.Count > 0)
            {
                string fullKey = VariableName.BuildSourcePrefix(parentFullKey, key);
                dataItemStack.Push(emr);
                ExpressionContext itemExpressionContext = new ExpressionContext(expressionContext, new ExpressionResource(expressionContext.Resource));
                DataItemResource dataItemResource = emr.CreateDataItemResource(fullKey, bentityOperation.Bentity);
                if (!itemExpressionContext.Resource.Variables.Contains(dataItemResource.GlobalName))
                {
                    itemExpressionContext.Resource.Providers.Add(new VariableExpressionResourceProvider(dataItemResource, null));
                }
                itemExpressionContext.VariableSources.Set(dataItemResource.GlobalName, Inquiry.Get(runningContext, bentityOperation.EntityName, emr.DataId));
                emr.Follows = Follows.Do(runningContext, fullKey, itemExpressionContext, dataItemStack);
                dataItemStack.Pop();
            }

            return emr;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="emr"></param>
        /// <param name="addOperation"></param>
        private void DoAdd(IRunningContext runningContext, Emr emr, AddOperation addOperation)
        {
            IDataIslandTransaction dataIslandTransaction = runningContext.ConvertDataIslandTransaction();
            DataKey dataKey = Data.AddToIsland(runningContext, dataIslandTransaction, addOperation.Bentity.Entity, DataStatus.New);

            addOperation.Execute(runningContext, dataKey.Id);
            emr.DataId = dataKey.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="emr"></param>
        /// <param name="modifyOperation"></param>
        private void DoModify(IRunningContext runningContext, Emr emr, ModifyOperation modifyOperation)
        {
            IDataIslandTransaction dataIslandTransaction = runningContext.ConvertDataIslandTransaction();
            DataKey dataKey = Data.AddToIsland(runningContext, dataIslandTransaction, modifyOperation.Bentity.Entity, DataStatus.Existing);

            modifyOperation.Execute(runningContext, dataKey.Id);
            emr.DataId = dataKey.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="emr"></param>
        /// <param name="deleteOperation"></param>
        private void DoDelete(IRunningContext runningContext, Emr emr, DeleteOperation deleteOperation)
        {
            DataKey dataKey = Data.GetDataKey(deleteOperation.Bentity.Entity);
            deleteOperation.Execute(runningContext, dataKey.Id);
            emr.DataId = dataKey.Id;
        }

        #endregion

        #region 模拟执行

        /// <summary>
        /// 模拟执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Emr Simulate(IRunningContext runningContext)
        {
            Emr emr = new Emr();
            emr.DataId = Comb.NewComb();
            return emr;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eml"></param>
        /// <returns></returns>
        private static string FullKey(Eml eml)
        {
            if (eml.Parent == null)
            {
                return eml.KeyInContainer;
            }
            return FullKey(eml.Parent) + "_" + eml.KeyInContainer;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ExpressionResource CreatePreconditionExpressionResource(IRunningContext runningContext)
        {
            if (Parent != null)
            {
                return Parent.CreateConditionExpressionResource(runningContext);
            }
            return ExpressionResource.Create(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ExpressionResource CreateConditionExpressionResource(IRunningContext runningContext)
        {
            ExpressionResource expressionResource;
            if (Parent != null)
            {
                expressionResource = Parent.CreateConditionExpressionResource(runningContext);
            }
            else
            {
                expressionResource = ExpressionResource.Create(runningContext);
            }

            Bentity bentity = runningContext.Service<IOperationService>().Get<BentityOperation>(Operation).Bentity;
            expressionResource.Providers.Add(new VariableExpressionResourceProvider(Comb.Empty, FullKey(this), bentity));

            return expressionResource;
        }
    }
}
