using System;
using System.Collections.Generic;
using System.Reflection;
using Ea.Expressive;
using Ea.Properties;

namespace Ea.Emit
{
    /// <summary>
    /// 估值语句分析
    /// </summary>
    internal static class EvalStatementParser
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="invokerType"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        internal static Func<object, object> Parse(Type invokerType, string evalStatement)
        {
#if DEBUG
            Debug.AssertIsNotNull(invokerType);
            Debug.AssertIsNotNull(evalStatement);
#endif

            string[] statements = evalStatement.Split('.');

            Type currentType = invokerType;

            if (statements.Length == 1)
            {
                // 单独优化
                return ParseStatement(currentType, statements[0], out currentType);
            }

            Handlers handlers = new Handlers(statements.Length);
            foreach (string statement in statements)
            {
                handlers.Add(ParseStatement(currentType, statement, out currentType));
            }

            return handlers.Invoke;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="memberStatement"></param>
        /// <param name="returnType"></param>
        /// <returns></returns>
        private static Func<object, object> ParseStatement(Type type, string memberStatement, out Type returnType)
        {
            if (memberStatement.EndsWith(")"))
            {
                // 方法
                return ParseMethod(type, memberStatement, out returnType);
            }
            if (memberStatement.EndsWith("]"))
            {
                // 索引
                return ParseIndexMethod(type, memberStatement, out returnType);
            }
            return ParseProperty(type, memberStatement, out returnType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="statement"></param>
        /// <param name="returnType"></param>
        /// <returns></returns>
        private static Func<object, object> ParseMethod(Type type, string statement, out Type returnType)
        {
            if(!statement.EndsWith("()"))
            {
                throw new NotSupportedException();
            }

            string memberName = statement.Substring(0, statement.Length - 2);
            MethodInfo methodInfo = type.GetMethod(memberName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, CUtil.EmptyTypes, null);
            if (methodInfo == null)
            {
                throw new EaException(String.Format(Resources.Ex_Ea_Emit_EvalStatementParser_MethodNotFound, type, memberName));
            }
            returnType = methodInfo.ReturnType;

            MethodHandler handler = DynamicMethodHelper.CreateMethodHandler(methodInfo);
            return delegate(object value)
                         {
                             //
                             return handler(value, CUtil.EmptyObjects);
                         };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        /// <returns></returns>
        private static int[] ParseIndexes(string statement)
        {
            string parameterString = statement.Trim();
            parameterString = parameterString.Substring(1, parameterString.Length - 2);
            string[] parts = parameterString.Split(',');
            List<int> list = new List<int>(parts.Length);
            foreach(string part in parts)
            {
                list.Add(Int32.Parse(part));
            }
            return list.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="statement"></param>
        /// <param name="returnType"></param>
        /// <returns></returns>
        private static Func<object, object> ParseIndexMethod(Type type, string statement, out Type returnType)
        {
            if (type.IsArray)
            {
                int[] indexes = ParseIndexes(statement);
                returnType = type.GetElementType();
                return delegate (object value)
                {
                    return ((Array)value).GetValue(indexes);
                };
            }

            PropertyInfo propertyInfo = type.GetProperty("Item", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty);
            if (propertyInfo == null)
            {
                // 
            }

            MethodInfo methodInfo = propertyInfo.GetGetMethod();
            returnType = methodInfo.ReturnType;
            MethodHandler handler = DynamicMethodHelper.CreateMethodHandler(methodInfo);

            string parameterString = statement.Trim();
            parameterString = parameterString.Substring(1, parameterString.Length - 2);
            object parameter = null;
            if (parameterString.StartsWith('"') && parameterString.EndsWith('"'))
            {
                parameter = StringExpression.Unescape(parameterString.Substring(1, parameterString.Length - 2));
            }
            else
            {
                parameter = Int32.Parse(parameterString);
            }

            return delegate (object value)
            {
                //
                return handler(value, new object[] {parameter});
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="statement"></param>
        /// <param name="returnType"></param>
        /// <returns></returns>
        private static Func<object, object> ParseProperty(Type type, string statement, out Type returnType)
        {
            PropertyInfo propertyInfo = type.GetProperty(statement, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (propertyInfo == null)
            {
                throw new EaException(Formatter.String("类型{0}没有名称为{1}的属性。", type, statement));
            }
            PropertyGetHandler handler = DynamicMethodHelper.CreatePropertyGetHandler(propertyInfo);
            returnType = propertyInfo.PropertyType;
            return delegate(object value)
                         {
                             //
                             return handler(value);
                         };
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class Handlers
        {
            private readonly Func<object, object>[] handlers;
            private int index;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="count"></param>
            public Handlers(int count)
            {
                handlers = new Func<object, object>[count];
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="handler"></param>
            public void Add(Func<object, object> handler)
            {
                handlers[index++] = handler;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="invoker"></param>
            /// <returns></returns>
            public object Invoke(object invoker)
            {
                object current = invoker;
                foreach(Func<object, object> handler in handlers)
                {
                    current = handler(current);
                }
                return current;
            }
        }
    }
}
