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
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Ea.Authentication;
using Ea.Data;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("00d77403-bc5b-4a59-85d7-cb3d69cb5478")] //0374d7005bbc594a85d7cb3d69cb5478
    public sealed class IslandSyncResult
    {
        private IslandEdataCreateCollection creates;
        private IslandEdataModifyCollection modifies;
        private IslandEdataDeleteCollection deletes;
        private IslandDataKeyTokenCollection dataKeyTokens;
        private IslandDataIntKeyTokenCollection dataIntKeyTokens;
        private IslandBentityDynamicEditingCollection dynamicEditings;
        private IslandExpressionCalcCollection calcs;

        /// <summary>
        /// 
        /// </summary>
        public IslandSyncResult()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIslandTransaction"></param>
        /// <param name="calcs"></param>
        internal IslandSyncResult(IRunningContext runningContext, IDataIslandTransaction dataIslandTransaction, IslandCalcInstructionCollection calcs, Dictionary<int, IslandCreateInstruction> createInstructions)
        {
            Kernel kernel = runningContext.Kernel;
            DataIslandInquiry islandInquiry = new DataIslandInquiry(dataIslandTransaction);

            foreach(DataIslandData data in dataIslandTransaction.GetAllChanged(true))
            {
                switch (data.DataStatus)
                {
                    case DataStatus.Deleting:
                        Deletes.Add(new IslandEdataDelete(data.DataKey));
                        break;

                    case DataStatus.Existing:
                        Modifies.Add(new IslandEdataModify(data));
                        CollectTokens(runningContext, islandInquiry, data);
                        CollectDynamicEditings(runningContext, islandInquiry, data);
                        break;

                    case DataStatus.New:
                        Edata edata = new Edata(runningContext.Service<IEntityService>().Get(data.Sn));
                        edata.UpdateBy(data);
                        IslandCreateInstruction createInstruction = null;
                        if (createInstructions != null)
                        {
                            createInstructions.TryGetValue(data.Sn, out createInstruction);
                        }
                        Creates.Add(new IslandEdataCreate(runningContext, edata, createInstruction));
                        CollectTokens(runningContext, islandInquiry, data);
                        CollectDynamicEditings(runningContext, islandInquiry, data);
                        break;
                }
            }

            if (calcs != null)
            {
                Dictionary<string, IslandCalcInstruction> uniqueCals = new();
                foreach (IslandCalcInstruction calc in calcs)
                {
                    uniqueCals[calc.Key] = calc;
                }

                foreach(IslandCalcInstruction calc in uniqueCals.Values)
                {
                    DoCalc(runningContext, islandInquiry, calc);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandEdataCreateCollection Creates
        {
            get { return creates ??= new IslandEdataCreateCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandEdataModifyCollection Modifies
        {
            get { return modifies ??= new IslandEdataModifyCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandEdataDeleteCollection Deletes
        {
            get { return deletes ??= new IslandEdataDeleteCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandDataKeyTokenCollection DataKeyTokens
        {
            get { return dataKeyTokens ??= new IslandDataKeyTokenCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandDataIntKeyTokenCollection DataIntKeyTokens
        {
            get { return dataIntKeyTokens ??= new IslandDataIntKeyTokenCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandBentityDynamicEditingCollection DynamicEditings
        {
            get { return dynamicEditings ??= new IslandBentityDynamicEditingCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IslandExpressionCalcCollection Calcs
        {
            get { return calcs ??= new IslandExpressionCalcCollection(); }
        }

        #region 收集本次涉及的标志

        /// <summary>
        /// 收集本次涉及的标志
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="islandInquiry"></param>
        /// <param name="data"></param>
        private void CollectTokens(IRunningContext runningContext, DataIslandInquiry islandInquiry, DataIslandData data)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(data.Sn);

            // 数据的标志发生变化
            if (entity.HasIdField)
            {
                if (entity.HasTokenField)
                {
                    if (data.ContainsItem(entity.TokenFieldName))
                    {
                        if (!DataKeyTokens.Contains(data.DataKey))
                        {
                            DataKeyTokens.Add(new IslandDataKeyToken(data.DataKey, (string)data[entity.TokenFieldName]));
                        }
                    }
                }
            }

            // 引用单表（查询出变化引用的标志，避免往返服务器查询）
            foreach (EntitySicite entitySicite in entity.Sicites)
            {
                if (data.ContainsItem(entitySicite.LocalIdFieldName))
                {
                    DataKey dataKey = new DataKey(entitySicite.TargetEntity.Sn, (Comb)data[entitySicite.LocalIdFieldName]);
                    if (!dataKey.IsIdEmpty && !DataKeyTokens.Contains(dataKey))
                    {
                        string token = islandInquiry.GetToken(runningContext, dataKey);
                        if (token != null)
                        {
                            DataKeyTokens.Add(new IslandDataKeyToken(dataKey, token));
                        }
                    }
                }
            }

            // 字典（查询出变化引用的标志，避免往返服务器查询）
            foreach (EntityIntCite entityIntCite in entity.IntCites)
            {
                if (data.ContainsItem(entityIntCite.LocalIdFieldName))
                {
                    DataIntKey dataIntKey = new DataIntKey(entityIntCite.TargetEntity.Sn, (int)data[entityIntCite.LocalIdFieldName]);
                    if (!dataIntKey.IsEmpty && !DataIntKeyTokens.Contains(dataIntKey))
                    {
                        string token = islandInquiry.GetToken(runningContext, dataIntKey);
                        if (token != null)
                        {
                            DataIntKeyTokens.Add(new IslandDataIntKeyToken(dataIntKey, token));
                        }
                    }
                }
            }

            // 引用多表（查询出变化引用的标志，避免往返服务器查询）
            foreach (EntityBicite entityBicite in entity.Bicites)
            {
                if (data.ContainsItem(entityBicite.LocalIdFieldName) || data.ContainsItem(entityBicite.LocalTargetFieldName))
                {
                    int dataKeyEntitySn;
                    if (data.ContainsItem(entityBicite.LocalTargetFieldName))
                    {
                        dataKeyEntitySn = (int)data[entityBicite.LocalTargetFieldName];
                    }
                    else
                    {
                        dataKeyEntitySn = islandInquiry.Get(runningContext, data.DataKey).GetInt32(entityBicite.LocalTargetFieldName);
                    }
                    Comb dataKeyId;
                    if (data.ContainsItem(entityBicite.LocalIdFieldName))
                    {
                        dataKeyId = (Comb)data[entityBicite.LocalIdFieldName];
                    }
                    else
                    {
                        dataKeyId = islandInquiry.Get(runningContext, data.DataKey).GetComb(entityBicite.LocalIdFieldName);
                    }
                    DataKey dataKey = new DataKey(dataKeyEntitySn, dataKeyId);
                    if (!dataKey.IsEmpty && !DataKeyTokens.Contains(dataKey))
                    {
                        string token = islandInquiry.GetToken(runningContext, dataKey);
                        if (token != null)
                        {
                            DataKeyTokens.Add(new IslandDataKeyToken(dataKey, token));
                        }
                    }
                }
            }

            // 
        }

        #endregion

        #region 收集本次涉及的动态可编辑性

        /// <summary>
        /// 收集本次涉及的动态可编辑性
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="islandInquiry"></param>
        /// <param name="data"></param>
        private void CollectDynamicEditings(IRunningContext runningContext, DataIslandInquiry islandInquiry, DataIslandData data)
        {
            Bentity bentity = runningContext.Service<IBentityService>().Get(data.DataKey.EntitySn);
            if (bentity.DynamicEditingFieldCount == 0)
            {
                return;
            }

            Edata edata = islandInquiry.Get(runningContext, data.DataKey);
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, bentity.ExpressionResource);
            expressionContext.VariableSources.Set(string.Empty, edata);
            IslandBentityDynamicEditing dynamicEditing = new IslandBentityDynamicEditing() { EntitySn = edata.EntitySn, DataId = edata.Id };
            foreach (Bfield bfield in bentity.Fields)
            {
                if (bfield.HasEditingDynamicCondition())
                {
                    bool result = bfield.GetEditingDynamicCondition().Evaluate<bool>(runningContext, expressionContext);
                    dynamicEditing.Items.AddValue(bfield.Name, result);
                }
            }
            DynamicEditings.Add(dynamicEditing);
        }

        #endregion

        #region 逐一计算表达式

        /// <summary>
        /// 逐一计算表达式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="islandInquiry"></param>
        /// <param name="instruction"></param>
        private void DoCalc(IRunningContext runningContext, DataIslandInquiry islandInquiry, IslandCalcInstruction instruction)
        {
            ExpressionResource expressionResource = ExpressionResource.Create(runningContext, true);
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, expressionResource);
            if (instruction.DataKey.IsEmpty)
            {
                foreach (IslandCalcMapItem mapItem in instruction.Map)
                {
                    DataItemResource.TryParseGlobalName(mapItem.SourcePrefix, out bool isMulti, out Comb ownerId, out _, out string itemName);
                    DataItemResource dataItemResource = DataItemResource.Create<Edata>(isMulti, ownerId, itemName, mapItem.Alias)
                        .AddSpecs(runningContext.Service<IBentityService>().Get(mapItem.DataKey.EntitySn).ToSpecs());
                    expressionResource.Providers.Add(new VariableExpressionResourceProvider(dataItemResource, null));
                    Edata data = islandInquiry.Get(runningContext, mapItem.DataKey);
                    expressionContext.VariableSources.Set(mapItem.SourcePrefix, data);
                }
            }
            else
            {
                // 简单映射
                DataItemResource dataItemResource = DataItemResource.Create<Edata>(false, Comb.Empty, string.Empty, string.Empty)
                        .AddSpecs(runningContext.Service<IBentityService>().Get(instruction.DataKey.EntitySn).ToSpecs());
                expressionResource.Providers.Add(new VariableExpressionResourceProvider(dataItemResource, null));
                Edata data = islandInquiry.Get(runningContext, instruction.DataKey);
                expressionContext.VariableSources.Set(string.Empty, data);
            }

            Expression expression = instruction.Expression;
            object value = expression.Evaluate(runningContext, expressionContext, typeof(object));
            if (value is bool valueBoolean)
            {
                Calcs.Add(new IslandExpressionCalc() { Key = instruction.Key, Expression = expression.ToString(), IsBoolean = true, Boolean = valueBoolean });
            }
            else
            {
                Calcs.Add(new IslandExpressionCalc() { Key = instruction.Key, Expression = expression.ToString(), String = value.ToString() });
            }
        }

        #endregion
    }
}
