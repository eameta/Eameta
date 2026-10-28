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
using System.Collections.Concurrent;
using System.Reflection;
using Ea.Concurrent;

namespace Ea.Emit
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ClassEmitCache
    {
        private readonly Type type;
        private InstantiateConstructorHandler constructor;
        private readonly ConcurrentDictionary<string, PropertySetHandler> propertySets = new ConcurrentDictionary<string,PropertySetHandler>();
        private readonly ConcurrentDictionary<string, Func<object, object>> evals = new ConcurrentDictionary<string, Func<object, object>>();
        private readonly ConcurrentDictionary<string, MethodHandler> methodHandlers = new ConcurrentDictionary<string, MethodHandler>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        internal ClassEmitCache(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            this.type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        public InstantiateConstructorHandler Constructor
        {
            get { return ConcurrentInitializer<InstantiateConstructorHandler>.EnsureInitialized(ref constructor, delegate { return DynamicMethodHelper.CreateInstantiateConstructorHandler(type, false); }); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public PropertySetHandler GetPropertySet(string name)
        {
            return propertySets.GetOrAdd(name, delegate
                                                              {
                                                                  PropertyInfo propertyInfo = type.GetProperty(name);
                                                                  if (propertyInfo == null)
                                                                  {
                                                                      throw new EmitException(String.Format("Cannot find property set: {0} in type: {1}.", name, type));
                                                                  }
                                                                  return DynamicMethodHelper.CreatePropertySetHandler(propertyInfo);
                                                              });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public Func<object, object> GetEval(string evalStatement)
        {
            return evals.GetOrAdd(evalStatement, delegate (string useless) { return EvalStatementParser.Parse(type, evalStatement); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="types"></param>
        /// <returns></returns>
        public MethodHandler GetMethodHandler(string name, Type[] types)
        {
            string key = String.Format("{0}({1})", name, CUtil.Join(types, ","));
            return methodHandlers.GetOrAdd(key, delegate (string useless)
            {
                                                    MethodInfo methodInfo = type.GetMethod(name, types);
                                                    if (methodInfo == null)
                                                    {
                                                        throw new EmitException(String.Format("Cannot find method: {0} in type: {1}.", key, type));
                                                    }
                                                    return DynamicMethodHelper.CreateMethodHandler(methodInfo);
                                                });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public MethodHandler GetMethodHandler(string name)
        {
            string key = String.Format("{0}()", name);
            return methodHandlers.GetOrAdd(key, delegate (string useless)
            {
                MethodInfo methodInfo = type.GetMethod(name);
                if (methodInfo == null)
                {
                    throw new EmitException(String.Format("Cannot find method: {0} in type: {1}.", key, type));
                }
                return DynamicMethodHelper.CreateMethodHandler(methodInfo);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static ClassEmitCache GetCache(Kernel kernel, Type type)
        {
            return (ClassEmitCache)kernel.ObjectPool.EnsureGet($"Class Emit Cache: {type.FullName}", delegate { return new ClassEmitCache(type); });
        }
    }
}