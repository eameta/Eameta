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

using Ea.Collections;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据排序器
    /// </summary>
    public sealed class EdataSorte
    {
        readonly List<Comparer> comparers;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <param name="orders"></param>
        public EdataSorte(IRunningContext runningContext, Entity entity, OrderCollection orders)
        {
            RunningContext = runningContext;
            Entity = entity;
            Orders = orders;

            comparers = new (orders.Count);
            foreach(Order order in orders)
            {
                comparers.Add(BuildComparer(entity, order));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private static Comparer BuildComparer(Entity entity, Order order)
        {
            if (order.Expression is VariableExpression variable)
            {
                if (string.IsNullOrEmpty(variable.VariableName.JoinPrefix))
                {
                    return new FieldComparer(entity.Fields[variable.VariableName.FieldName], order.Ascending);
                }
            }

            return new ExpressionComparer(entity, order.Expression, order.Ascending);
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public OrderCollection Orders
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        private IRunningContext RunningContext
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data1"></param>
        /// <param name="data2"></param>
        /// <returns></returns>
        public int Compare(Edata data1, Edata data2)
        {
            foreach(Comparer comparer in comparers)
            {
                int result = comparer.Compare(RunningContext, data1, data2);
                if (result != 0)
                {
                    return result;
                }
            }
            return 0;
        }

        #region 比较器

        /// <summary>
        /// 比较器基类
        /// </summary>
        private abstract class Comparer
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="data1"></param>
            /// <param name="data2"></param>
            /// <returns></returns>
            public abstract int Compare(IRunningContext runningContext, Edata data1, Edata data2);
        }

        /// <summary>
        /// 字段比较器
        /// </summary>
        private sealed class FieldComparer: Comparer
        {
            readonly EntityField field;
            readonly bool asc;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="field"></param>
            /// <param name="desc"></param>
            public FieldComparer(EntityField field, bool asc)
            {
                this.field = field;
                this.asc = asc;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="data1"></param>
            /// <param name="data2"></param>
            /// <returns></returns>
            public override int Compare(IRunningContext runningContext, Edata data1, Edata data2)
            {
                object value1 = data1[field],
                    value2 = data2[field];
                if (asc)
                {
                    return BaseTypeUtil.Compare(value1, value2);
                }
                else
                {
                    return BaseTypeUtil.Compare(value2, value1);
                }
            }
        }

        /// <summary>
        /// 表达式比较器
        /// </summary>
        private sealed class ExpressionComparer : Comparer
        {
            readonly Expression expression;
            readonly bool asc;
            readonly Entity entity;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entity"></param>
            /// <param name="expression"></param>
            /// <param name="asc"></param>
            public ExpressionComparer(Entity entity, Expression expression, bool asc)
            {
                this.expression = expression;
                this.asc = asc;
                this.entity = entity;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="data1"></param>
            /// <param name="data2"></param>
            /// <returns></returns>
            public override int Compare(IRunningContext runningContext, Edata data1, Edata data2)
            {
                ExpressionContext expressionContext = new ExpressionContext(entity.ExpressionResource);

                expressionContext.VariableSources.Set(entity.SourcePrefix, data1);
                object value1 = expression.Evaluate(runningContext, expressionContext, typeof(object));

                expressionContext.VariableSources.Set(entity.SourcePrefix, data2);
                object value2 = expression.Evaluate(runningContext, expressionContext, typeof(object));

                if (asc)
                {
                    return BaseTypeUtil.Compare(value1, value2);
                }
                else
                {
                    return BaseTypeUtil.Compare(value2, value1);
                }
            }
        }

        #endregion
    }
}
