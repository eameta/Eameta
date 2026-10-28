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

using Ea.Concurrent;
using Ea.Expressive;
using Ea.Security;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExtensionManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Kernel kernel;
        private readonly CowDictionary<string, Lazy<Extension>> cache = new CowDictionary<string, Lazy<Extension>>();

        /// <summary>
        /// 扩展管理器
        /// </summary>
        /// <param name="kernel"></param>
        public ExtensionManager(Kernel kernel)
        {
            this.kernel = kernel;
        }

        /// <summary>
        /// 获取表达式对应的扩展
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public Extension Get(Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            return InternalGet(AddinTypes.All, expression);
        }

        /// <summary>
        /// 获取表达式对应的扩展
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public Extension Get(AddinTypes addinTypes, Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            return InternalGet(addinTypes, expression);
        }

        /// <summary>
        /// 非虚的具有缺省构造函数的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension SimpleClass(AddinTypes addinTypes, params Type[] baseTypes)
        {
            return InternalGet(addinTypes, ExtensionExpression.SimpleClass(baseTypes));
        }

        /// <summary>
        /// 非虚的具有缺省构造函数的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension SimpleClass(params Type[] baseTypes)
        {
            return InternalGet(AddinTypes.All, ExtensionExpression.SimpleClass(baseTypes));
        }

        /// <summary>
        /// 非虚的具有缺省构造函数的且实现了指定类型的类型（多个类型为或者关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension SimpleClassOr(params Type[] baseTypes)
        {
            return InternalGet(AddinTypes.All, ExtensionExpression.SimpleClassOr(baseTypes));
        }

        /// <summary>
        /// 非虚的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension ConcreteClass(AddinTypes addinTypes, params Type[] baseTypes)
        {
            return InternalGet(addinTypes, ExtensionExpression.ConcreteClass(baseTypes));
        }

        /// <summary>
        /// 非虚的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension ConcreteClass(params Type[] baseTypes)
        {
            return InternalGet(AddinTypes.All, ExtensionExpression.ConcreteClass(baseTypes));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        private Extension InternalGet(AddinTypes addinTypes, Expression expression)
        {
#if DEBUG
            Debug.AssertIsNotNull(expression);
#endif
            string expressionText = expression.ToString();
            var lazyExtension = cache.GetOrAdd(expressionText, key => new Lazy<Extension>(() => Load(addinTypes, expression, key),
                LazyThreadSafetyMode.ExecutionAndPublication));
            return lazyExtension.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public ICollection<T> CreateInstances<T>(AddinTypes addinTypes)
        {
            return InternalGet(addinTypes, ExtensionExpression.SimpleClass(typeof (T))).CreateInstances<T>(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public ICollection<T> CreateInstances<T>()
        {
            return InternalGet(AddinTypes.All, ExtensionExpression.SimpleClass(typeof (T))).CreateInstances<T>(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<Extension> AllExtensions()
        {
            var extensions = new List<Extension>();
            foreach (var lazy in cache.Values)
            {
                if (lazy.IsValueCreated)
                {
                    extensions.Add(lazy.Value);
                }
            }
            return extensions;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return cache.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public TimeSpan GetTimeConsuming()
        {
            TimeSpan timeConsuming = new TimeSpan();
            foreach (var lazy in cache.Values)
            {
                if (lazy.IsValueCreated)
                {
                    timeConsuming += lazy.Value.TimeConsuming;
                }
            }
            return timeConsuming;
        }

        /// <summary>
        /// 载入扩展信息（从缓存文件或直接分析得到）
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="expression"></param>
        /// <param name="expressionText"></param>
        /// <returns></returns>
        private Extension Load(AddinTypes addinTypes, Expression expression, string expressionText)
        {
            Logger.Start(string.Format("Load Extension \"{0}\"", expressionText), "Load Extension");

            try
            {
                // 反射查找，并记录耗时
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                List<Type> types = new ExtensionFinder(kernel.Addin, addinTypes).Find(expression);
                stopwatch.Stop();

                return new Extension(expressionText, types, false, stopwatch.Elapsed);
            }
            finally
            {
                Logger.Stop();
            }
        }
    }
}