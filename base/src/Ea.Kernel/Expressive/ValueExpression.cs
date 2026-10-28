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
using System.Linq;

namespace Ea.Expressive
{
    /// <summary>
    /// 直接值表达式
    /// </summary>
    public abstract class ValueExpression : OperandExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public abstract object ObjectValue
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public override bool IsEvaluable(ExpressionResource expressionResource)
        {
            return true;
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
            return ObjectValue;
        }

        /// <summary>
        /// 不分析子表达式
        /// </summary>
        internal override bool DisableParseChildren => true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static ValueExpression Create(object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);

            Type valueType = value.GetType();
            if (valueType == BaseTypeUtil.TypeDecimal)
            {
                return new DecimalExpression((decimal) value);
            }
            if (valueType == BaseTypeUtil.TypeInt32)
            {
                return new Int32Expression((int) value);
            }
            if (valueType == BaseTypeUtil.TypeString)
            {
                return new StringExpression((string) value);
            }
            if (valueType == BaseTypeUtil.TypeBoolean)
            {
                return (bool) value ? (ValueExpression) TrueExpression.Instance : FalseExpression.Instance;
            }
            if (valueType == BaseTypeUtil.TypeDateTime)
            {
                return new DateTimeExpression((DateTime) value);
            }
            if (valueType == BaseTypeUtil.TypeDateTimeOffset)
            {
                return new DateTimeOffsetExpression((DateTimeOffset) value);
            }
            if (valueType == BaseTypeUtil.TypeComb)
            {
                return new CombExpression((Comb) value);
            }
            return new StringExpression(value.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static ValueExpression Create(bool value)
        {
            return value ? (ValueExpression)new TrueExpression() : new FalseExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static Expression[] CreateAll(params int[] values)
        {
            Expression[] expressions = new Expression[values.Length];
            for(int i = 0; i < values.Length; i++)
            {
                expressions[i] = Create(values[i]);
            }
            return expressions;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static Expression[] CreateAll(params Comb[] values)
        {
            Expression[] expressions = new Expression[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                expressions[i] = Create(values[i]);
            }
            return expressions;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static Expression[] CreateAll(IEnumerable<Comb> values)
        {
            List<Expression> expressions = new();
            foreach (Comb value in values)
            {
                expressions.Add(Create(value));
            }
            return expressions.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static Expression[] CreateAll(params string[] values)
        {
            Expression[] expressions = new Expression[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                expressions[i] = Create(values[i]);
            }
            return expressions;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static Expression[] CreateAll(IEnumerable<string> values)
        {
            List<Expression> expressions = new();
            foreach (string value in values)
            {
                expressions.Add(Create(value));
            }
            return expressions.ToArray();
        }
    }
}