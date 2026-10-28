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
using Ea.Expressive;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class ExtensionExpression : FunctionExpression, ISimpleEvaluatable
    {
        /// <summary>
        /// 
        /// </summary>
        protected ExtensionExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        protected ExtensionExpression(params Expression[] children)
            : base(children)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        object ISimpleEvaluatable.Evaluate(ExpressionContext expressionContext, Type resultType)
        {
#if DEBUG
            Debug.AssertIsNotNull(resultType);
            Debug.AssertIsNotNull(expressionContext);
#endif

            ExtensionExpressionContextProvider provider = (ExtensionExpressionContextProvider) expressionContext.Providers.Get(string.Empty);
            return Evaluate(provider.Type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        protected abstract bool Evaluate(Type type);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            throw new NotSupportedException();
        }

        #region 扩展点约束表达式工具方法

        /// <summary>
        /// 非虚的具有缺省构造函数的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public static Expression SimpleClass(params Type[] baseTypes)
        {
            Expression typeExpression = null;
            foreach (Type baseType in baseTypes)
            {
                typeExpression = And(typeExpression, new TypeAssignableFromExpression(baseType));
            }
            return And(new TypeIsClassExpression(), And(Not(new TypeIsAbstractExpression()), And(typeExpression, new TypeConstructorExpression())));
        }

        /// <summary>
        /// 非虚的具有缺省构造函数的且实现了指定类型的类型（多个类型为或者关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public static Expression SimpleClassOr(params Type[] baseTypes)
        {
            Expression typeExpression = null;
            foreach (Type baseType in baseTypes)
            {
                typeExpression = Or(typeExpression, new TypeAssignableFromExpression(baseType));
            }
            return And(new TypeIsClassExpression(), And(Not(new TypeIsAbstractExpression()), And(typeExpression, new TypeConstructorExpression())));
        }

        /// <summary>
        /// 非虚的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public static Expression ConcreteClass(params Type[] baseTypes)
        {
            Expression typeExpression = null;
            foreach (Type baseType in baseTypes)
            {
                typeExpression = And(typeExpression, new TypeAssignableFromExpression(baseType));
            }
            return And(new TypeIsClassExpression(), And(Not(new TypeIsAbstractExpression()), typeExpression));
        }

        /// <summary>
        /// 非虚的、具有缺省构造函数并具有指定特征的类型
        /// </summary>
        /// <param name="attributeType"></param>
        /// <param name="inherit"></param>
        /// <returns></returns>
        public static Expression AttributeSimpleClass(Type attributeType, bool inherit)
        {
            return And(new TypeIsClassExpression(),
                          And(Not(new TypeIsAbstractExpression()),
                                And(new TypeAttributeExpression(attributeType, inherit),
                                     new TypeConstructorExpression())));
        }

        /// <summary>
        /// 非虚的、实现了指定类型的、具有缺省构造函数的并具有指定特征的类型
        /// </summary>
        /// <param name="baseType"></param>
        /// <param name="attributeType"></param>
        /// <param name="inherit"></param>
        /// <returns></returns>
        public static Expression AttributeSimpleClass(Type baseType, Type attributeType, bool inherit)
        {
            return And(new TypeIsClassExpression(),
                          And(Not(new TypeIsAbstractExpression()),
                                And(new TypeAssignableFromExpression(baseType),
                                     And(new TypeAttributeExpression(attributeType, inherit), new TypeConstructorExpression()))));
        }

        /// <summary>
        /// 非虚的、实现了指定类型（多个）的、具有缺省构造函数的并具有指定特征的类型
        /// </summary>
        /// <param name="baseType"></param>
        /// <param name="attributeType"></param>
        /// <param name="inherit"></param>
        /// <param name="implementTypes"></param>
        /// <returns></returns>
        public static Expression AttributeSimpleClass(Type baseType, Type attributeType, bool inherit, params Type[] implementTypes)
        {
            Expression expression = And(new TypeIsClassExpression(),
                                        And(Not(new TypeIsAbstractExpression()),
                                            And(new TypeAssignableFromExpression(baseType),
                                                And(new TypeAttributeExpression(attributeType, inherit), new TypeConstructorExpression()))));
            foreach (Type implementType in implementTypes)
            {
                expression = And(expression, new TypeAssignableFromExpression(implementType));
            }
            return expression;
        }

        /// <summary>
        /// 非虚的且实现了指定类型的且具有指定特征的类型
        /// </summary>
        /// <param name="baseType"></param>
        /// <param name="attributeType"></param>
        /// <param name="inherit"></param>
        /// <returns></returns>
        public static Expression AttributeConcreteClass(Type baseType, Type attributeType, bool inherit)
        {
            return And(ConcreteClass(baseType), new TypeAttributeExpression(attributeType, inherit));
        }

        /// <summary>
        /// 具有指定特征的枚举型
        /// </summary>
        /// <param name="attributeType"></param>
        /// <param name="inherit"></param>
        /// <returns></returns>
        public static Expression AttributeEnum(Type attributeType, bool inherit)
        {
            return And(new TypeIsEnumExpression(), new TypeAttributeExpression(attributeType, inherit));
        }

        #endregion
    }
}