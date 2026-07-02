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
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class VariableExpression : OperandExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PREFIX = "${";
        /// <summary>
        /// 
        /// </summary>
        public const char PREFIX_CHAR1 = '$';
        /// <summary>
        /// 
        /// </summary>
        public const char PREFIX_CHAR2 = '{';
        /// <summary>
        /// 
        /// </summary>
        public const string SUFFIX = "}";
        /// <summary>
        /// 
        /// </summary>
        public const char SUFFIX_CHAR = '}';

        /// <summary>
        /// 数据源前缀分隔符号
        /// </summary>
        public const char SOURCE_PREFIX_DIVIDER_CHAR = ':';
        /// <summary>
        /// 
        /// </summary>
        public const string SOURCE_PREFIX_DIVIDER = ":";

        /// <summary>
        /// 关联前缀起始符号
        /// </summary>
        public const char JOIN_PREFIX_BEGIN_CHAR = '[';
        /// <summary>
        /// 
        /// </summary>
        public const string JOIN_PREFIX_BEGIN = "[";

        /// <summary>
        /// 关联前缀结束符号
        /// </summary>
        public const char JOIN_PREFIX_END_CHAR = ']';
        /// <summary>
        /// 
        /// </summary>
        public const string JOIN_PREFIX_END = "]";

        private readonly string name;
        private VariableName variableName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public VariableExpression(string name)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            this.name = name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableName"></param>
        public VariableExpression(VariableName variableName)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            this.variableName = variableName;
            name = variableName.FullName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public VariableName VariableName
        {
            get { return variableName ??= new VariableName(name); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append(PREFIX).Append(name).Append(SUFFIX);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new VariableExpressionDisplayText(name));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new VariableExpression(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public override bool IsEvaluable(ExpressionResource expressionResource)
        {
            return !expressionResource.Queriables.ContainsImpl(VariableName.SourcePrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            return expressionContext.VariableSources.Get<IVariableSource>(runningContext, VariableName.SourcePrefix).GetItem(runningContext, VariableName);
        }

        #region 静态工具方法

        /// <summary>
        /// 确保表达式尽量使用别名
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public static Expression ToAlias(Expression expression, ExpressionResource expressionResource)
        {
            if (expression == null || expressionResource == null)
            {
                return expression;
            }
            return expression.Replace(expressionResource.ToAlias);
        }

        /// <summary>
        /// 确保表达式尽量使用全名
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public static Expression ToGlobal(Expression expression, ExpressionResource expressionResource)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 确保表达式尽量使用别名
        /// </summary>
        /// <param name="orders"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public static OrderCollection ToAlias(OrderCollection orders, ExpressionResource expressionResource)
        {
            if (orders == null || orders.Count == 0 || expressionResource == null)
            {
                return orders;
            }

            OrderCollection results = new OrderCollection(orders.Count);
            foreach(Order order in orders)
            {
                Expression expression = order.Expression.Replace(expressionResource.ToAlias);
                if (Object.ReferenceEquals(expression, order.Expression))
                {
                    results.Add(order);
                }
                else
                {
                    results.Add(new Order(expression, order.Ascending));
                }
            }

            return results;
        }

        #region 找出给定表达式中的所有 <see cref="VariableExpression"/> 表达式

        /// <summary>
        /// 轮询给定表达式中的所有 <see cref="VariableExpression"/> 表达式，返回假则提前结束循环
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="predicate"></param>
        public static void ForEach(Expression expression, Predicate<VariableExpression> predicate)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            ArgumentValidation.CheckNull(nameof(predicate), predicate);

            ForEach(expression, (Expression expression) =>
            {
                if (expression is VariableExpression variable)
                {
                    return predicate(variable);
                }
                return true;
            });
        }

        /// <summary>
        /// 找出给定表达式中的所有 <see cref="VariableExpression"/> 表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static List<VariableExpression> FindAll(Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);

            List<VariableExpression> results = new List<VariableExpression>();

            ForEach(expression, item =>
            {
                if (item is VariableExpression variable)
                {
                    results.Add(variable);
                }
            });

            return results;
        }

        #endregion

        #region 是否是变量或查询量

        /// <summary>
        /// 是否是变量或查询量
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static bool IsVariable(Expression expression)
        {
            return expression is VariableExpression;
        }

        #endregion

        #region 确保左边表达式为变量表达式，如果左边不是，则左右交换，确保左边为变量。否则返回假。

        /// <summary>
        /// 确保左边表达式为变量表达式，如果左边不是，则左右交换，确保左边为变量。否则返回假。
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool EnsureLeftVariable(ref Expression left, ref Expression right)
        {
            if (left is VariableExpression)
            {
                return true;
            }

            if (right is VariableExpression)
            {
                Expression tempory = left;
                left = right;
                right = tempory;
                return true;
            }

            return false;
        }

        #endregion

        #region 快速创建

        #region 等于

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(string variableName, object value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(value), value);
            return new EqExpression(new VariableExpression(variableName), ValueExpression.Create(value));
        }

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(VariableName variableName, object value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(value), value);
            return new EqExpression(new VariableExpression(variableName), ValueExpression.Create(value));
        }

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(VariableName variableName, Expression value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(value), value);
            return new EqExpression(new VariableExpression(variableName), value);
        }

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(string variableName, Comb value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            return new EqExpression(new VariableExpression(variableName), new CombExpression(value));
        }

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(VariableName variableName, Comb value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            return new EqExpression(new VariableExpression(variableName), new CombExpression(value));
        }

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(string variableName, int value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            return new EqExpression(new VariableExpression(variableName), new Int32Expression(value));
        }

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(VariableName variableName, int value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            return new EqExpression(new VariableExpression(variableName), new Int32Expression(value));
        }

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(string variableName, long value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            return new EqExpression(new VariableExpression(variableName), new Int64Expression(value));
        }

        /// <summary>
        /// 等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Eq(VariableName variableName, long value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            return new EqExpression(new VariableExpression(variableName), new Int64Expression(value));
        }

        #endregion

        /// <summary>
        /// IN
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        public static Expression In(string variableName, params object[] values)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            Expression[] valueExpressions = new Expression[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                valueExpressions[i] = ValueExpression.Create(values[i]);
            }
            return new InExpression(new VariableExpression(variableName), valueExpressions);
        }

        /// <summary>
        /// IN
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        public static Expression In(string variableName, Array values)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(values), values);
            Expression[] valueExpressions = new Expression[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                valueExpressions[i] = ValueExpression.Create(values.GetValue(i));
            }
            return new InExpression(new VariableExpression(variableName), valueExpressions);
        }

        /// <summary>
        /// 大于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Gt(string variableName, object value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(value), value);
            if (value is Array array)
            {
                return In(variableName, array);
            }
            return new GtExpression(new VariableExpression(variableName), ValueExpression.Create(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Ge(string variableName, object value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(value), value);
            return new GeExpression(new VariableExpression(variableName), ValueExpression.Create(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Lt(string variableName, object value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(value), value);
            return new LtExpression(new VariableExpression(variableName), ValueExpression.Create(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Le(string variableName, object value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(value), value);
            return new LeExpression(new VariableExpression(variableName), ValueExpression.Create(value));
        }

        /// <summary>
        /// 不等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Ne(string variableName, object value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            ArgumentValidation.CheckNull(nameof(value), value);
            return new NeExpression(new VariableExpression(variableName), ValueExpression.Create(value));
        }

        /// <summary>
        /// 不等于
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression Ne(VariableName variableName, object value)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);
            return new NeExpression(new VariableExpression(variableName), ValueExpression.Create(value));
        }

        #endregion

        #endregion
    }
}