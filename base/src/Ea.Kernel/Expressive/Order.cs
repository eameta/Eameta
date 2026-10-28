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
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Ea.Expressive
{
    /// <summary>
    /// 排序表达式
    /// </summary>
    [Serializable]
    public sealed class Order
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string WHITESPACE_ASC = " ASC";
        /// <summary>
        /// 
        /// </summary>
        internal const string WHITESPACE_DESC = " DESC";

        private readonly Expression expression;
        private readonly bool ascending;
        private Expression reduceEvaluated;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="direction"></param>
        public Order( Expression expression, OrderDirection direction )
            : this( expression, direction == OrderDirection.Asc )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="ascending"></param>
        public Order( Expression expression, bool ascending )
        {
            ArgumentValidation.CheckNull( nameof(expression), expression );

            this.expression = expression;
            reduceEvaluated = expression;
            this.ascending = ascending;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression Expression
        {
            get { return expression; }
        }

        /// <summary>
        /// 化简估值后的表达式
        /// </summary>
        internal Expression ReduceEvaluated
        {
            get { return reduceEvaluated; }
        }

        /// <summary>
        /// 正序
        /// </summary>
        public bool Ascending
        {
            get { return ascending; }
        }

        /// <summary>
        /// 排序方向
        /// </summary>
        public OrderDirection Direction
        {
            get { return Ascending ? OrderDirection.Asc : OrderDirection.Desc; }
        }

        /// <summary>
        /// 化简估值表达式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        internal void ReduceEvaluate( IRunningContext runningContext, ExpressionContext expressionContext )
        {
            reduceEvaluated = expression.Reduce( runningContext, expressionContext );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return ToString( this );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public OrderCollection ToOrders()
        {
            return new OrderCollection(this);
        }

        #region 静态方法

        /// <summary>
        /// 升序
        /// </summary>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static Order Asc( string variableName )
        {
            return new Order( new VariableExpression( variableName ), true );
        }

        /// <summary>
        /// 升序
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static Order Asc( Expression expression )
        {
            return new Order( expression, true );
        }

        /// <summary>
        /// 降序
        /// </summary>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static Order Desc( string variableName )
        {
            return new Order( new VariableExpression( variableName ), false );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static Order Desc( Expression expression )
        {
            return new Order( expression, false );
        }

        /// <summary>
        /// 加入排序条件到条件集合中（已经加入的条件自动跳过）
        /// </summary>
        /// <param name="orders"></param>
        /// <param name="order"></param>
        public static void Add( ICollection<Order> orders, Order order )
        {
            ArgumentValidation.CheckNull( nameof(orders), orders );
            ArgumentValidation.CheckNull( nameof(order), order );

            foreach ( Order member in orders )
            {
                if ( member.Expression.ToString() == order.Expression.ToString() )
                {
                    return;
                }
            }

            orders.Add( order );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        internal static string ToString( Order order )
        {
            Debug.Assert( order != null );

            if ( order.Ascending )
            {
                return order.Expression.ToString();
            }
            else
            {
                return String.Concat( order.Expression.ToString(), WHITESPACE_DESC );
            }
        }

        /// <summary>
        /// 分析 数据格式如:${XXX}, ${YYY} DESC, ${ZZZ} ASC 的文本为排序集合
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public static OrderCollection Parse(Kernel kernel, string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new OrderCollection();
            }

            OrderCollection orders = new OrderCollection();

            List<char> buffer = new List<char>();
            bool inString = false;
            int bracketCounter = 0;
            foreach (char chr in text)
            {
                // 另外还需考虑\"和\\的情况
                if (chr == '"')
                {
                    if (inString)
                    {
                        // 结束字符串
                        inString = false;
                    }
                    else
                    {
                        // 进入字符串
                        inString = true;
                    }
                }
                else if (chr == Formatter.LEFT_BRACKET_CHAR)
                {
                    // 括号数加一
                    if (!inString)
                    {
                        bracketCounter++;
                    }
                }
                else if (chr == Formatter.RIGHT_BRACKET_CHAR)
                {
                    // 括号数减一
                    if (!inString)
                    {
                        bracketCounter--;
                    }
                }
                else if (chr == Formatter.COMMA_CHAR && bracketCounter == 0)
                {
                    if (TryParseOrderAndAddInto(kernel, orders, buffer))
                    {
                        buffer.Clear();
                        continue;
                    }
                }
                buffer.Add(chr);
            }

            if (buffer.Count > 0)
            {
                if (!TryParseOrderAndAddInto(kernel, orders, buffer))
                {
                    throw new EaException(String.Format("分析排序表达式格式异常：{0}", text));
                }
            }

            return orders;
        }

        /// <summary>
        /// 尝试分析缓冲区中的Order表达式，并加入，返回是否成功
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="orders"></param>
        /// <param name="buffer"></param>
        /// <returns>是否成功</returns>
        private static bool TryParseOrderAndAddInto( Kernel kernel, OrderCollection orders, List<char> buffer )
        {
            // 逗号分段后各段可能残留分隔符周边的空白（尤其逗号后的空格）；需去除后再解析，
            // 否则表达式 RawText 会保留该空白，与 OrderCollection.ToString() 的 ", " 分隔拼接后产生重复空格
            string expressionString = new string( buffer.ToArray() ).Trim();

            try
            {
                Order order;
                if (expressionString.EndsWith(WHITESPACE_DESC, StringComparison.OrdinalIgnoreCase))
                {
                    Expression expression = kernel.Plain.Deserialize<Expression>(expressionString.Substring(0, expressionString.Length - WHITESPACE_DESC.Length));
                    order = new Order(expression, false);
                }
                else if (expressionString.EndsWith(WHITESPACE_ASC, StringComparison.OrdinalIgnoreCase))
                {
                    Expression expression = kernel.Plain.Deserialize<Expression>(expressionString.Substring(0, expressionString.Length - WHITESPACE_ASC.Length));
                    order = new Order(expression, true);
                }
                else
                {
                    Expression expression = kernel.Plain.Deserialize<Expression>(expressionString);
                    order = new Order(expression, true);
                }

                orders.Add(order);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 改变
        /// </summary>
        /// <param name="orders"></param>
        /// <param name="changing"></param>
        /// <returns></returns>
        public static OrderCollection Change( OrderCollection orders, ExpressionResourceChanging changing )
        {
            if ( orders == null )
            {
                return orders;
            }

            OrderCollection renamedOrders = new OrderCollection();
            foreach ( Order order in orders )
            {
                Expression renamedExpression = order.Expression.Replace(Expression.CreateChangeHandler(changing));
                renamedOrders.Add( new Order( renamedExpression, order.Ascending ) );
            }

            return renamedOrders;
        }

        #endregion
    }
}