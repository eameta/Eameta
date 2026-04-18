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

using Ea.Data.Grouping;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [DataItemResource]
    [TypeAbbreviation(nameof(QueryOrders))]
    [XmlSerializable]
    [GuidAttribute("a5617f03-d085-47d0-9577-4c92f127f0bc")] //037f61a585d0d04795774c92f127f0bc
    public sealed class QueryOrders
    {
        /// <summary>
        /// 
        /// </summary>
        public QueryOrders()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public OrderCollection Default
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get => Orders.Count == 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public OrderCollection ToOrders()
        {
            OrderCollection orders = new OrderCollection();
            foreach(QueryOrder order in Orders)
            {
                orders.Add(order.Order);
            }
            return orders;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orders"></param>
        public void Append(OrderCollection orders)
        {
            ArgumentValidation.CheckNull(nameof(orders), orders);
            foreach(Order order in orders)
            {
                Orders.Append(order);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetNextOrdinal()
        {
            return Orders.GetNextOrdinal();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public (OrderDirection?, int, int) GetDirection(string joinPrefix, Bfield bfield)
        {
            ArgumentValidation.CheckNull(nameof(bfield), bfield);

            if (Orders == null || Orders.Count == 0)
            {
                return (null, -1, -1);
            }

            IList<EntityField> fields = bfield.EntityFields;
            if (fields.Count != 1)
            {
                return (null, -1, -1);
            }

            EntityField field = fields[0];
            int index = 0;
            foreach(QueryOrder order in Orders)
            {
                if (order.Order.Expression is VariableExpression variable)
                {
                    if (variable.VariableName.JoinPrefix == (joinPrefix??String.Empty)
                        && variable.VariableName.FieldName == field.Name)
                    {
                        // 注意这里返回顺序，而不是序数
                        return (order.Order.Direction, index, order.Ordinal);
                    }
                }
                index++;
            }
            return (null, -1, -1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public (OrderDirection?, int, int) GetDirection(string joinPrefix, EntityField field)
        {
            ArgumentValidation.CheckNull(nameof(field), field);

            int index = 0;
            foreach (QueryOrder order in Orders)
            {
                if (order.Order.Expression is VariableExpression variable)
                {
                    if (variable.VariableName.JoinPrefix == (joinPrefix ?? String.Empty)
                        && variable.VariableName.FieldName == field.Name)
                    {
                        // 注意这里返回顺序，而不是序数
                        return (order.Order.Direction, index, order.Ordinal);
                    }
                }
                index++;
            }
            return (null, -1, -1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public (OrderDirection?, int, int) GetDirection(Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);

            int index = 0;
            foreach (QueryOrder order in Orders)
            {
                if (order.Order.Expression == expression)
                {
                    // 注意这里返回顺序，而不是序数
                    return (order.Order.Direction, index, order.Ordinal);
                }
                index++;
            }
            return (null, -1, -1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupByItem"></param>
        /// <returns></returns>
        public (OrderDirection?, int, int) GetDirection(GroupByItem groupByItem)
        {
            ArgumentValidation.CheckNull(nameof(groupByItem), groupByItem);
            if (groupByItem.Field != null)
            {
                return GetDirection(groupByItem.JoinPrefix, groupByItem.Field);
            }
            else
            {
                return GetDirection(groupByItem.Expression);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <param name="ordinal"></param>
        public void Asc(string joinPrefix, Bfield bfield, int ordinal)
        {
            Toggle(joinPrefix, bfield, OrderDirection.Asc, ordinal);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupByItem"></param>
        /// <param name="ordinal"></param>
        public void Asc(GroupByItem groupByItem, int ordinal)
        {
            if (groupByItem.Field != null)
            {
                Toggle(groupByItem.JoinPrefix, groupByItem.Field, OrderDirection.Asc, ordinal);
            }
            else
            {
                Toggle(groupByItem.Expression, OrderDirection.Asc, ordinal);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <param name="ordinal"></param>
        public void Desc(string joinPrefix, Bfield bfield, int ordinal)
        {
            Toggle(joinPrefix, bfield, OrderDirection.Desc, ordinal);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupByItem"></param>
        /// <param name="ordinal"></param>
        public void Desc(GroupByItem groupByItem, int ordinal)
        {
            if (groupByItem.Field != null)
            {
                Toggle(groupByItem.JoinPrefix, groupByItem.Field, OrderDirection.Desc, ordinal);
            }
            else
            {
                Toggle(groupByItem.Expression, OrderDirection.Desc, ordinal);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        public void None(string joinPrefix, Bfield bfield)
        {
            Toggle(joinPrefix, bfield, null, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupByItem"></param>
        public void None(GroupByItem groupByItem)
        {
            if (groupByItem.Field != null)
            {
                Toggle(groupByItem.JoinPrefix, groupByItem.Field, null, 0);
            }
            else
            {
                Toggle(groupByItem.Expression, null, 0);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <param name="direction"></param>
        /// <param name="ordinal"></param>
        private void Toggle(string joinPrefix, Bfield bfield, OrderDirection? direction, int ordinal)
        {
            IList<EntityField> fields = bfield.EntityFields;
            if (fields.Count != 1)
            {
                return;
            }

            EntityField field = fields[0];
            Toggle(joinPrefix, field, direction, ordinal);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        /// <param name="direction"></param>
        /// <param name="ordinal"></param>
        private void Toggle(string joinPrefix, EntityField field, OrderDirection? direction, int ordinal)
        {
            QueryOrder target = null;
            foreach (QueryOrder order in Orders)
            {
                if (order.Order.Expression is VariableExpression variable)
                {
                    if (variable.VariableName.JoinPrefix == (joinPrefix ?? String.Empty)
                        && variable.VariableName.FieldName == field.Name)
                    {
                        target = order;
                        break;
                    }
                }
            }

            if (direction == null)
            {
                if (target != null)
                {
                    Orders.Remove(target.Ordinal);
                }
            }
            else if (direction.Value == OrderDirection.Asc)
            {
                if (target != null)
                {
                    Orders.Remove(target.Ordinal);
                }

                QueryOrder queryOrder = new QueryOrder() { Ordinal = ordinal };
                queryOrder.Order = Order.Asc(new VariableName(null, joinPrefix, field.Name).CreateVariable());
                Orders.Add(queryOrder);
            }
            else
            {
                if (target != null)
                {
                    Orders.Remove(target.Ordinal);
                }

                QueryOrder queryOrder = new QueryOrder() { Ordinal = ordinal };
                queryOrder.Order = Order.Desc(new VariableName(null, joinPrefix, field.Name).CreateVariable());
                Orders.Add(queryOrder);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="direction"></param>
        /// <param name="ordinal"></param>
        private void Toggle(Expression expression, OrderDirection? direction, int ordinal)
        {
            QueryOrder target = null;
            foreach (QueryOrder order in Orders)
            {
                if (order.Order.Expression == expression)
                {
                    target = order;
                    break;
                }
            }

            if (direction == null)
            {
                if (target != null)
                {
                    Orders.Remove(target.Ordinal);
                }
            }
            else if (direction.Value == OrderDirection.Asc)
            {
                if (target != null)
                {
                    Orders.Remove(target.Ordinal);
                }

                QueryOrder queryOrder = new QueryOrder() { Ordinal = ordinal };
                queryOrder.Order = Order.Asc(expression);
                Orders.Add(queryOrder);
            }
            else
            {
                if (target != null)
                {
                    Orders.Remove(target.Ordinal);
                }

                QueryOrder queryOrder = new QueryOrder() { Ordinal = ordinal };
                queryOrder.Order = Order.Desc(expression);
                Orders.Add(queryOrder);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public QueryOrderCollection Orders
        {
            get;
        } = new QueryOrderCollection();
    }
}
