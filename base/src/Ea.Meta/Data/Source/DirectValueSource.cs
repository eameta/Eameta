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
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Operational;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Source
{
    /// <summary>
    /// 直接值数据源
    /// </summary>
    [UsualMetaModel]
    [XmlSerializable]
    [GuidAttribute("8bb67d03-7b52-4819-964b-8b29b053473b")] //037db68b527b1948964b8b29b053473b
    public sealed class DirectValueSource : DataSource
    {
        /// <summary>
        /// 数据类型的系统类型
        /// </summary>
        public Type DataNetType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataType DataType
        {
            get;
            private set;
        }

        /// <summary>
        /// 长度
        /// </summary>
        public int Length
        {
            get;
            set;
        }

        /// <summary>
        /// 精度
        /// </summary>
        public byte Precision
        {
            get;
            set;
        }

        /// <summary>
        /// 小数位
        /// </summary>
        public byte Scale
        {
            get;
            set;
        }

        /// <summary>
        /// 初始值（直接表达式）
        /// </summary>
        public Expression InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 初始值（布尔类型专用）
        /// </summary>
        public Expression InitialValue4Boolean
        {
            get;
            set;
        }

        #region 查询方式的初始值

        /// <summary>
        /// 查询表
        /// </summary>
        public string QueryEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 查询操作
        /// </summary>
        public Comb QueryOperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityOperation QueryOperation
        {
            get;
            private set;
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        public Expression QueryCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 查询排序
        /// </summary>
        public OrderCollection QueryOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 查询表达式
        /// </summary>
        public Expression QueryValue
        {
            get;
            set;
        }

        /// <summary>
        /// 空值的替代值
        /// </summary>
        public Expression QueryValueIfNull
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataItemResource QueryDataItemResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource QueryExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 执行查询
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private object ExecuteQuery(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ExpressionContext queryExpressionContext = new ExpressionContext(expressionContext, QueryExpressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(queryExpressionContext, false);
            if (QueryOperation != null)
            {
                QueryOperation.ProcessCriteria(runningContext, Principal.Current, criteria, true);
            }
            if (!Expression.IsNullOrEmpty(QueryCondition))
            {
                criteria.Add(QueryCondition);
            }

            if (DataExpression.CheckAggregation(QueryValue))
            {
                // 标量查询
                object value = criteria.ExecuteScalar(QueryValue);
                if (value == null && !Expression.IsNullOrEmpty(QueryValueIfNull))
                {
                    value = QueryValueIfNull.Evaluate(runningContext, expressionContext, DataNetType);
                }
                return value;
            }
            else
            {
                // 限制记录数的普通查询
                if (QueryOrders != null)
                {
                    criteria.AddOrder(QueryOrders);
                }
                criteria.SetMaxResults(1)
                    .AddSelect(QueryValue);
                SimpleTable st = criteria.GetSimpleTable();
                if (st.Rows.Count == 1)
                {
                    return st.Rows[0][0];
                }
                else if (!Expression.IsNullOrEmpty(QueryValueIfNull))
                {
                    return QueryValueIfNull.Evaluate(runningContext, expressionContext, DataNetType);
                }
                else
                {
                    return null;
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            DataType = DataTypeFactory.Instance.Get(DataNetType, Length, Precision, Scale);

            if (!string.IsNullOrEmpty(QueryEntityName))
            {
                Bentity queryBentity = runningContext.Service<IBentityService>().Get(QueryEntityName);
                QueryDataItemResource = DataItemResource.Create<Edata>(true, Parent.DataResourceOwnerId, $"{Id}_Query", string.Empty).AddSpecs(queryBentity);
                QueryExpressionResource = new ExpressionResource(ExpressionResource);
                QueryExpressionResource.Providers.Add(new VariableExpressionResourceProvider(QueryDataItemResource, "查询数据"));
                QueryExpressionResource.Queriables.Set(string.Empty);

                if (!QueryOperationId.IsEmpty)
                {
                    QueryOperation = runningContext.Service<IOperationService>().Get<BentityOperation>(QueryOperationId);
                }
            }

            // 注意统一按照DataType类型存放规格，方便查找
            DataItemResource = DataItemResource.Create(DataNetType, false, Parent.DataResourceOwnerId, Id.ToString())
                .AddSpec(typeof(DataType), DataType)
                .AddDisplayName(ModelComment);
            ParameterDataItemResources.Add(DataItemResource);
            if (IsMultiple)
            {
                // 上一条
                Previous = DataItemResource.Create(DataNetType, false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Previous)}")
                    .AddSpec(typeof(DataType), DataType)
                    .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketPrevious0, new PlainMultilingualText(ModelComment)));
                ParameterDataItemResources.Add(Previous);
                // 下一条
                Next = DataItemResource.Create(DataNetType, false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Next)}")
                    .AddSpec(typeof(DataType), DataType)
                    .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketNext0, new PlainMultilingualText(ModelComment)));
                ParameterDataItemResources.Add(Next);
            }
            ExpressionResource.ToReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override ICollection GetMultipleData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (Expression.IsNullOrEmpty(InitialValue))
            {
                return null;
            }
            return InitialValue.Evaluate<ICollection>(runningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override object GetSingleData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            // 优先用布尔值表达式
            if (DataNetType == typeof(bool))
            {
                if (!Expression.IsNullOrEmpty(InitialValue4Boolean))
                {
                    return InitialValue4Boolean.Evaluate(runningContext, expressionContext, DataNetType);
                }
            }

            // 其次用标量查询
            if (!string.IsNullOrEmpty(QueryEntityName))
            {
                return ExecuteQuery(runningContext, expressionContext);
            }

            // 最后用任意表达式
            if (!Expression.IsNullOrEmpty(InitialValue))
            {
                return InitialValue.Evaluate(runningContext, expressionContext, DataNetType);
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(DataType);

            ExpressionResource expressionResource = Parent.ExpressionResource;
            if (!Expression.IsNullOrEmpty(InitialValue))
            {
                builder.AppendFormat(", 初始值：{0}", InitialValue.GetDisplayPlain(runningContext, expressionResource));
            }

            return builder.ToString();
        }
    }
}
