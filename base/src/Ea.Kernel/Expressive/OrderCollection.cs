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
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.PlainSerialization;
using Ea.Xml;

namespace Ea.Expressive
{
    /// <summary>
    /// 排序条件集合
    /// </summary>
    [Serializable]
    public sealed class OrderCollection : IEnumerable<Order>, IXmlIgnoreDynamic
    {
        private readonly List<Order> list = new List<Order>();

        /// <summary>
        /// 排序条件集合
        /// </summary>
        public OrderCollection(): this(0)
        {
        }

        /// <summary>
        /// 排序条件集合
        /// </summary>
        /// <param name="count"></param>
        public OrderCollection(int count)
        {
            list = new List<Order>(count);
        }

        /// <summary>
        /// 排序条件集合
        /// </summary>
        /// <param name="orders"></param>
        public OrderCollection( params Order[] orders ): this(orders.Length)
        {
            AddRange( orders );
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        public void Add( Order order )
        {
            ArgumentValidation.CheckNull( nameof(order), order );
            list.Add( order );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orders"></param>
        public void AddRange( IEnumerable<Order> orders )
        {
            ArgumentValidation.CheckNull( nameof(orders), orders );
            foreach ( Order order in orders )
            {
                Add( order );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            list.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public bool Contains(string sourcePrefix, string joinPrefix, string fieldName)
        {
            foreach (Order order in list)
            {
                if (order.Expression is VariableExpression variableExpression)
                {
                    if (variableExpression.VariableName.Equals(sourcePrefix, joinPrefix, fieldName))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public int IndexOf(Order order)
        {
            ArgumentValidation.CheckNull(nameof(order), order);
            return list.IndexOf(order);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        public void Remove( Order order )
        {
            ArgumentValidation.CheckNull( nameof(order), order );
            list.Remove( order );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void RemoveAt(int index)
        {
            list.RemoveAt(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <param name="order"></param>
        public void Insert(int index, Order order)
        {
            ArgumentValidation.CheckNull(nameof(order), order);
            list.Insert(index, order);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Order this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if ( Count == 0 )
            {
                return null;
            }

            // 特殊处理只有一个成员的情况，提高效率
            if ( Count == 1 )
            {
                return list[0].ToString();
            }

            StringBuilder builder = new StringBuilder();
            foreach ( Order order in this )
            {
                builder.Append( order.ToString() ).Append(Formatter.COMMA_SPACE);
            }
            builder.Length = builder.Length - Formatter.COMMA_SPACE.Length;
            return builder.ToString();
        }

        #region IEnumerable<Order> 成员

        IEnumerator<Order> IEnumerable<Order>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<OrderCollection>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, OrderCollection value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override OrderCollection Deserialize(Kernel kernel, string text)
            {
                return Order.Parse(kernel, text);
            }
        }

        #endregion

        #region IXmlIgnoreDynamic.IsXmlIgnore

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => Count == 0;
        }

        #endregion
    }
}