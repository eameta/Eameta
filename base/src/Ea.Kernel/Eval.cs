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
using Ea.Concurrent;
using Ea.Emit;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class Eval
    {
        /// <summary>
        /// 
        /// </summary>
        public const string GET_TYPE_NAME = "GetType().Name";
        /// <summary>
        /// 
        /// </summary>
        public const string GET_TYPE_FULL_NAME = "GetType().FullName";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="invoker"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static object Do(Kernel kernel, object invoker, string evalStatement)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(invoker), invoker);
            ArgumentValidation.CheckNull(nameof(evalStatement), evalStatement);
            return ClassEmitCache.GetCache(kernel, invoker.GetType()).GetEval(evalStatement)(invoker);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="invoker"></param>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static T Do<T>(Kernel kernel, object invoker, string evalStatement)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(invoker), invoker);
            ArgumentValidation.CheckNull(nameof(evalStatement), evalStatement);
            object result = ClassEmitCache.GetCache(kernel, invoker.GetType()).GetEval(evalStatement)(invoker);
            if (result is T strongTypeResult)
            {
                return strongTypeResult;
            }
            else if (result == null)
            {
                if (!typeof(T).IsValueType)
                {
                    return default(T);
                }
            }
            throw new CodeException($"估值计算结果类型不符合预期，期望是{typeof(T)}，实际是{result?.GetType()}。");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="target"></param>
        /// <param name="propertyName"></param>
        /// <param name="value"></param>
        public static void SetProperty(Kernel kernel, object target, string propertyName, object value)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(target), target);
            ArgumentValidation.CheckNull(nameof(propertyName), propertyName);
            ClassEmitCache.GetCache(kernel, target.GetType()).GetPropertySet(propertyName)(target, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="operand1"></param>
        /// <param name="operand2"></param>
        /// <returns></returns>
        public static object Add(Kernel kernel, object operand1, object operand2)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(operand1), operand1);
            ArgumentValidation.CheckNull(nameof(operand2), operand2);
            MethodHandler handler = ClassEmitCache.GetCache(kernel, typeof(ArithmeticHelper)).GetMethodHandler("Add", new Type[] { operand1.GetType(), operand2.GetType() });
            return handler(null, new object[] {operand1, operand2});
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="operand1"></param>
        /// <param name="operand2"></param>
        /// <returns></returns>
        public static object Subtract(Kernel kernel, object operand1, object operand2)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(operand1), operand1);
            ArgumentValidation.CheckNull(nameof(operand2), operand2);
            MethodHandler handler = ClassEmitCache.GetCache(kernel, typeof(ArithmeticHelper)).GetMethodHandler("Subtract", new Type[] { operand1.GetType(), operand2.GetType() });
            return handler(null, new object[] { operand1, operand2 });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="operand1"></param>
        /// <param name="operand2"></param>
        /// <returns></returns>
        public static object Multiply(Kernel kernel, object operand1, object operand2)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(operand1), operand1);
            ArgumentValidation.CheckNull(nameof(operand2), operand2);
            MethodHandler handler = ClassEmitCache.GetCache(kernel, typeof(ArithmeticHelper)).GetMethodHandler("Multiply", new Type[] { operand1.GetType(), operand2.GetType() });
            return handler(null, new object[] { operand1, operand2 });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="operand1"></param>
        /// <param name="operand2"></param>
        /// <returns></returns>
        public static object Divide(Kernel kernel, object operand1, object operand2)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(operand1), operand1);
            ArgumentValidation.CheckNull(nameof(operand2), operand2);
            MethodHandler handler = ClassEmitCache.GetCache(kernel, typeof(ArithmeticHelper)).GetMethodHandler("Divide", new Type[] { operand1.GetType(), operand2.GetType() });
            return handler(null, new object[] { operand1, operand2 });
        }
    }
}