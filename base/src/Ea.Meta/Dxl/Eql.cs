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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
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
using System.Xml;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b6877603-36e4-4117-aa28-24a463246339")] //037687b6e4361741aa2824a463246339
    public sealed class Eql
    {
        Eqls children;

        /// <summary>
        /// 
        /// </summary>
        public Eql()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentityOperation"></param>
        public Eql(BentityOperation bentityOperation)
        {
            Operation = bentityOperation.Id;

            Fields = new EqlFields();
            BentityBfields readables = bentityOperation.Readables.Fields;
            foreach (Bfield bfield in bentityOperation.Bentity.Fields)
            {
                if (!readables.IsInclude(bfield.Name))
                {
                    continue;
                }

                foreach(EntityField field in bfield.EntityFields)
                {
                    Fields.Add(new EqlField() { Name = field.Name });
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Eqls Container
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
        public Eql Parent
        {
            get { return Container?.Parent; }
        }

        /// <summary>
        /// 操作标识（允许无操作查询时，可为空）
        /// </summary>
        public Comb Operation
        {
            get;
            set;
        }

        /// <summary>
        /// 允许无操作查询，且无法用Join关系推导时，用于指定查询表
        /// </summary>
        public string EntityName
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
        /// 筛选条件
        /// </summary>
        public Expression Condition
        {
            get;
            set;
        }

        /// <summary>
        /// 视图主表筛选条件
        /// </summary>
        public Expression PrimaryCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 排序条件
        /// </summary>
        public OrderCollection Orders
        {
            get;
            set;
        }

        /// <summary>
        /// 连接关系
        /// </summary>
        public string Join
        {
            get;
            set;
        }

        /// <summary>
        /// 分页参数
        /// </summary>
        public EqlPaging Paging
        {
            get;
            set;
        }

        /// <summary>
        /// 启用总记录数
        /// </summary>
        public bool EnableTotal
        {
            get;
            set;
        }

        /// <summary>
        /// 字段集合
        /// </summary>
        public EqlFields Fields
        {
            get;
            set;
        }

        /// <summary>
        /// 子查询集合
        /// </summary>
        public Eqls Children
        {
            get { return children ?? (children = new Eqls() { Parent = this }); }
            set
            {
                children = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        #region 模拟查询

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentFullKey"></param>
        /// <param name="key"></param>
        /// <param name="dataItemStack"></param>
        /// <returns></returns>
        internal Eqr SimulateDoQuery(IRunningContext runningContext, string parentFullKey, string key, Stack<EqrData> dataItemStack)
        {
            Eqr eqr = new Eqr();

            //
            BentityOperation bentityOperation = runningContext.Service<IOperationService>().Get<BentityOperation>(Operation);
            Edata data1;
            if (bentityOperation.Bentity.Entity.IsView)
            {
                data1 = new Edata(bentityOperation.Bentity.Entity);
            }
            else
            {
                data1 = bentityOperation.Bentity.CreateNew(runningContext);
            }

            if (Fields != null && Fields.Count > 0)
            {
                foreach (Edata edata in data1.ToList())
                {
                    EqrData eqrData = new EqrData();
                    eqrData.SetEdata(runningContext, Fields, edata);
                    eqr.DataTable.Add(eqrData);
                }
            }

            // 子数据
            string fullKey = VariableName.BuildSourcePrefix(parentFullKey, key);
            foreach (EqrData eqrData in eqr.DataTable)
            {
                dataItemStack.Push(eqrData);
                if (Children != null)
                {
                    eqrData.Children = Children.SimulateDoQuery(runningContext, fullKey, dataItemStack);
                }
                dataItemStack.Pop();
            }

            return eqr;
        }

        #endregion

        #region 执行查询

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentFullKey"></param>
        /// <param name="key"></param>
        /// <param name="expressionContext"></param>
        /// <param name="dataItemStack"></param>
        /// <returns></returns>
        internal Eqr DoQuery(IRunningContext runningContext, string parentFullKey, string key, ExpressionContext expressionContext, Stack<EqrData> dataItemStack)
        {
            Eqr eqr = new Eqr();

            Bentity queryBentity = GetQueryBentity(runningContext); ;
            BentityOperation queryOperation = null;

            if (!Operation.IsEmpty)
            {
                Operation operation = runningContext.Service<IOperationService>().Get(Operation);
                // 检查操作权限
                operation.Check(runningContext, false);
                queryOperation = operation as BentityOperation;
            }

            QueryData(runningContext, expressionContext, dataItemStack, queryBentity, queryOperation, eqr);

            string fullKey = VariableName.BuildSourcePrefix(parentFullKey, key);
            foreach (EqrData eqrData in eqr.DataTable)
            {
                dataItemStack.Push(eqrData);
                ExpressionContext itemExpressionContext = new ExpressionContext(expressionContext, new ExpressionResource(expressionContext.Resource));
                DataItemResource dataItemResource = eqrData.CreateDataItemResource(fullKey);
                if (!itemExpressionContext.Resource.Variables.Contains(dataItemResource.GlobalName))
                {
                    itemExpressionContext.Resource.Providers.Add(new VariableExpressionResourceProvider(dataItemResource, null));
                }
                itemExpressionContext.VariableSources.Set(dataItemResource.GlobalName, eqrData.VariableSource);
                if (Children != null)
                {
                    eqrData.Children = Children.DoQuery(runningContext, fullKey, itemExpressionContext, dataItemStack);
                }
                dataItemStack.Pop();
            }
            return eqr;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="dataItemStack"></param>
        /// <param name="queryBentity"></param>
        /// <param name="queryOperation"></param>
        /// <param name="eqr"></param>
        private void QueryData(IRunningContext runningContext, ExpressionContext expressionContext, Stack<EqrData> dataItemStack, Bentity queryBentity, BentityOperation queryOperation, Eqr eqr)
        {
            EqrData parentDataItem = dataItemStack.Count == 0 ? null : dataItemStack.Peek();

            string queriableGlobalName;
            expressionContext = new ExpressionContext(expressionContext, CreateConditionExpressionResource(runningContext, true, out queriableGlobalName));
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, false);

            if (queryOperation != null)
            {
                queryOperation.ProcessCriteria(runningContext, Principal.Current, criteria, false);
            }

            // Join关系
            Expression conditionFromJoin = null;
            bool hasIdFilterFromJoin = false;
            if (parentDataItem != null)
            {
                Edata parentData = (Edata)parentDataItem.VariableSource;
                JoinSequence joinSequence;
                if (TryGetJoinSequence(runningContext, parentData.EntityName, out joinSequence))
                {
                    if (joinSequence.Count > 1)
                    {
                        throw new EaException(string.Format("Join relation \"{0}\" is more than 1 level.", joinSequence));
                    }

                    JoinSegment joinSegment = joinSequence.First;
                    // 简化
                    if (joinSegment.IsNegative)
                    {
                        // 从父级到当前为负向关系
                        if (joinSegment.IdCiting != null)
                        {
                            conditionFromJoin = joinSegment.IdCiting.BuildEq(queriableGlobalName, null, parentData.DataKey);
                        }
                        else
                        {
                            conditionFromJoin = joinSegment.IntCite.BuildEq(queriableGlobalName, null, parentData.IntId);
                        }
                    }
                    else
                    {
                        // 从父级到当前为正向关系
                        hasIdFilterFromJoin = true;
                        if (joinSegment.IdCiting != null)
                        {
                            criteria.Add(VariableExpression.Eq(new VariableName(queriableGlobalName, null, queryBentity.Entity.IdFieldName), parentData.GetDataKey(joinSegment.IdCiting).Id));
                        }
                        else
                        {
                            criteria.Add(VariableExpression.Eq(new VariableName(queriableGlobalName, null, queryBentity.Entity.IntIdFieldName), parentData.GetDataIntKey(joinSegment.IntCite).Id));
                        }
                    }
                }
            }

            // 筛选条件
            bool hasIdFilterFromCondition = false;
            if (Condition != null && !Condition.IsEmpty)
            {
                VariableExpression.ForEach(Condition, variableExpression =>
                {
                    VariableName variableName = variableExpression.VariableName;
                    if ((string.IsNullOrEmpty(variableName.SourcePrefix) || variableName.SourcePrefix == queriableGlobalName)
                        && string.IsNullOrEmpty(variableName.JoinPrefix)
                        && (variableName.FieldName == queryBentity.Entity.IdFieldName || variableName.FieldName == queryBentity.Entity.IntIdFieldName))
                    {
                        hasIdFilterFromCondition = true;
                        return false;
                    }
                    return true;
                });
                criteria.Add(Condition);
            }

            // 无操作，且查询表仅支持无操作单查询时，检查条件是否含有单数据条件
            if (queryOperation == null && (queryBentity.NonoperationInquiry & NonoperationInquiryMode.Batch) == 0)
            {
                if(!(hasIdFilterFromJoin || hasIdFilterFromCondition))
                {
                    // 条件中均不含有Id筛选（单查询）
                    throw new EaException("Require single data condition.");
                }
            }

            // 排序
            if (Orders != null && Orders.Count > 0)
            {
                criteria.AddOrder(Orders);
            }

            if (EnableTotal)
            {
                eqr.Total = criteria.GetRecordCount();
            }

            List<EqlField> actualFields = new List<EqlField>();
            Dictionary<string, Bfield> queryFieldBfields = CreateQueryFieldBfields(queryBentity);
            if (queryOperation != null)
            {
                foreach (EqlField eqlField in Fields)
                {
                    if (!IsQueryFieldVisible(runningContext, queryFieldBfields, eqlField.Name))
                    {
                        continue;
                    }

                    // 操作筛选字段
                    actualFields.Add(eqlField);
                    criteria.AddSelect(new VariableName(null, null, eqlField.Name).CreateVariable());
                }
            }
            else
            {
                foreach (EqlField eqlField in Fields)
                {
                    if (queryBentity.IsFieldInNonoperationInquiry(eqlField.Name)
                        && IsQueryFieldVisible(runningContext, queryFieldBfields, eqlField.Name))
                    {
                        actualFields.Add(eqlField);
                        criteria.AddSelect(new VariableName(null, null, eqlField.Name).CreateVariable());
                    }
                }
            }

            IList<Edata> dataList;
            // 分页参数
            if (Paging != null)
            {
                if (queryBentity.Entity.IsView && PrimaryCondition != null && !PrimaryCondition.IsEmpty)
                {
                    dataList = Paging.Process(runningContext, criteria, ViewCriteriaCreated, eqr);
                }
                else
                {
                    dataList = Paging.Process(runningContext, criteria, null, eqr);
                }
            }
            else
            {
                // 无分页参数时，默认限制最大返回记录数，避免返回数据过大导致的性能问题
                criteria.SetMaxResults(EqlPaging.MAX_LIMIT);
                if (queryBentity.Entity.IsView && PrimaryCondition != null && !PrimaryCondition.IsEmpty)
                {
                    dataList = criteria.List(ViewCriteriaCreated);
                }
                else
                {
                    dataList = criteria.List();
                }
            }
            eqr.Count = dataList.Count;

            if (actualFields.Count > 0)
            {
                foreach (Edata edata in dataList)
                {
                    EqrData eqrData = new EqrData();
                    eqrData.SetEdata(runningContext, actualFields, edata);
                    eqr.DataTable.Add(eqrData);
                }
            }
        }

        /// <summary>
        /// 构建实体字段名到字段模型的映射（用于字段授权过滤）
        /// </summary>
        /// <param name="bentity"></param>
        /// <returns></returns>
        internal static Dictionary<string, Bfield> CreateQueryFieldBfields(Bentity bentity)
        {
            Dictionary<string, Bfield> bfields = new Dictionary<string, Bfield>(StringComparer.Ordinal);
            foreach (Bfield bfield in bentity.Fields)
            {
                if (bfield.EntityFields == null)
                {
                    continue;
                }

                foreach (EntityField entityField in bfield.EntityFields)
                {
                    bfields[entityField.Name] = bfield;
                }
            }
            return bfields;
        }

        /// <summary>
        /// 检查查询字段对当前用户是否可见
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfields"></param>
        /// <param name="entityFieldName"></param>
        /// <returns></returns>
        internal static bool IsQueryFieldVisible(IRunningContext runningContext, Dictionary<string, Bfield> bfields, string entityFieldName)
        {
            Bfield bfield;
            if (bfields.TryGetValue(entityFieldName, out bfield))
            {
                return bfield.CheckPurview(runningContext, BfieldRightUsage.Query);
            }

            // 未建模到字段模型的实体字段不参与字段授权
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="primaryCriteria"></param>
        private void ViewCriteriaCreated(IDao dao, ICriteria primaryCriteria)
        {
            primaryCriteria.Add(PrimaryCondition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="key"></param>
        /// <param name="joinSequence"></param>
        /// <returns></returns>
        private bool TryGetJoinSequence(IRunningContext runningContext, string entityName, out JoinSequence joinSequence)
        {
            if (!String.IsNullOrEmpty(Join))
            {
                return JoinSequence.TryParse(runningContext, entityName, Join, out joinSequence);
            }

            joinSequence = null;
            return false;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eql"></param>
        /// <returns></returns>
        private static string FullKey(Eql eql)
        {
            if (eql.Parent == null)
            {
                return eql.KeyInContainer;
            }
            return FullKey(eql.Parent) + "_" + eql.KeyInContainer;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Bentity GetQueryBentity(IRunningContext runningContext)
        {
            // 操作指定查询表
            if (!Operation.IsEmpty)
            {
                return runningContext.Service<IOperationService>().Get<BentityOperation>(Operation).Bentity;
            }
            
            // 直接指定查询表
            if (!String.IsNullOrEmpty(EntityName))
            {
                return runningContext.Service<IBentityService>().Get(EntityName);
            }

            // 通过Join关系推导
            if (Parent == null && String.IsNullOrEmpty(Join))
            {
                throw new EaException("Cannot get the inquiring entity.");
            }
            Bentity bentity = runningContext.Service<IBentityService>().Get(JoinSequence.Parse(runningContext, Parent.GetQueryBentity(runningContext).EntityName, Join).EndEntity.Name);
            if (bentity.NonoperationInquiry == NonoperationInquiryMode.None)
            {
                throw new EaException(string.Format("Entity {0} doesn't permit nonoperation inquiring.", bentity.EntityName));
            }
            return bentity;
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
            return CreateConditionExpressionResource(runningContext, true, out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="forQuery"></param>
        /// <param name="variableGlobalName"></param>
        /// <returns></returns>
        private ExpressionResource CreateConditionExpressionResource(IRunningContext runningContext, bool forQuery, out string variableGlobalName)
        {
            ExpressionResource expressionResource;
            if (Parent != null)
            {
                expressionResource = Parent.CreateConditionExpressionResource(runningContext, false, out _);
            }
            else
            {
                expressionResource = ExpressionResource.Create(runningContext);
            }

            Bentity bentity = GetQueryBentity(runningContext);
            VariableExpressionResourceProvider variableExpressionResourceProvider;
            expressionResource.Providers.Add(variableExpressionResourceProvider = new VariableExpressionResourceProvider(Comb.Empty, FullKey(this), bentity, string.Empty));
            variableGlobalName = variableExpressionResourceProvider.VariableSourceGlobalName;
            if (forQuery)
            {
                expressionResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);
            }
            return expressionResource;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsView(IRunningContext runningContext)
        {
            return GetQueryBentity(runningContext).Entity.IsView;
        }

        /// <summary>
        /// 获取查询的主表（视图）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Bentity GetQueryPrimaryBentity(IRunningContext runningContext)
        {
            // 操作指定查询表
            if (!Operation.IsEmpty)
            {
                return runningContext.Service<IBentityService>().Get(runningContext.Service<IOperationService>().Get<BentityOperation>(Operation).Bentity.Entity.ViewPrimaryEntityName);
            }

            // 直接指定查询表
            if (!String.IsNullOrEmpty(EntityName))
            {
                return runningContext.Service<IBentityService>().Get(runningContext.Service<IEntityService>().Get(EntityName).ViewPrimaryEntityName);
            }

            // 通过Join关系推导
            if (Parent == null && String.IsNullOrEmpty(Join))
            {
                throw new EaException("Cannot get the inquiring entity.");
            }
            Bentity bentity = runningContext.Service<IBentityService>().Get(JoinSequence.Parse(runningContext, Parent.GetQueryBentity(runningContext).EntityName, Join).EndEntity.Name);
            if (bentity.NonoperationInquiry == NonoperationInquiryMode.None)
            {
                throw new EaException(string.Format("Entity {0} doesn't permit nonoperation inquiring.", bentity.EntityName));
            }
            return runningContext.Service<IBentityService>().Get(bentity.Entity.ViewPrimaryEntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ExpressionResource CreatePrimaryConditionExpressionResource(IRunningContext runningContext)
        {
            return CreatePrimaryConditionExpressionResource(runningContext, true, out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="forQuery"></param>
        /// <param name="variableGlobalName"></param>
        /// <returns></returns>
        private ExpressionResource CreatePrimaryConditionExpressionResource(IRunningContext runningContext, bool forQuery, out string variableGlobalName)
        {
            ExpressionResource expressionResource;
            if (Parent != null)
            {
                expressionResource = Parent.CreateConditionExpressionResource(runningContext, false, out _);
            }
            else
            {
                expressionResource = ExpressionResource.Create(runningContext);
            }

            Bentity bentity = GetQueryPrimaryBentity(runningContext);
            VariableExpressionResourceProvider variableExpressionResourceProvider;
            expressionResource.Providers.Add(variableExpressionResourceProvider = new VariableExpressionResourceProvider(Comb.Empty, FullKey(this), bentity));
            variableGlobalName = variableExpressionResourceProvider.VariableSourceGlobalName;
            if (forQuery)
            {
                expressionResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);
            }
            return expressionResource;
        }

    }
}
