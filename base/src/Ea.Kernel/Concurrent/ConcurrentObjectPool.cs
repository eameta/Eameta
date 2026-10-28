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

using Ea.Collections;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;

namespace Ea.Concurrent
{
    /// <summary>
    /// 并发对象池（尽量采用无阻塞方式）
    /// </summary>
    public sealed class ConcurrentObjectPool: IDisposable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly CowDictionary<string, Lazy<object>> dictionary;
        private bool disposed;

        /// <summary>
        /// 并发对象池（尽量采用无阻塞方式）
        /// </summary>
        public ConcurrentObjectPool()
        {
            dictionary = new CowDictionary<string, Lazy<object>>();
        }

        #region 获取对象，没有时自动创建

        /// <summary>
        /// 获取对象，没有时自动创建
        /// </summary>
        /// <param name="key"></param>
        /// <param name="handler">创建动作（只执行一次）</param>
        /// <returns></returns>
        public object EnsureGet(string key, Func<object> handler)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            ArgumentValidation.CheckNull(nameof(handler), handler);

            // GetOrAdd 是原子操作，线程安全。
            // Lazy<object> 确保对于同一个 key，handler 只会执行一次。
            var lazyObject = dictionary.GetOrAdd(key, k =>
                new Lazy<object>(() =>
                {
                    Logger.Info($"ConcurrentObjectPool Creating Object for Key: {k}");
                    object value = handler();
                    if (value == null)
                    {
                        throw new ArgumentNullException(nameof(value), "Factory method returned null.");
                    }
                    return value;
                }, LazyThreadSafetyMode.ExecutionAndPublication // 使用线程安全模式
            ));

            return lazyObject.Value; // 触发延迟初始化（如果尚未初始化）
        }

        #endregion

        #region 获取指定类型的单例

        /// <summary>
        /// 获取指定类型的单例，没有时自动创建
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetSingleton<T>() where T : new()
        {
            return (T) EnsureGet(typeof (T).FullName, delegate { return new T(); });
        }

        /// <summary>
        /// 获取指定类型的单例，没有时自动创建
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="handler"></param>
        /// <returns></returns>
        public T GetSingleton<T>(Func<T> handler)
        {
            ArgumentValidation.CheckNull(nameof(handler), handler);
            return (T) EnsureGet(typeof (T).FullName, delegate { return handler(); });
        }

        /// <summary>
        /// 获取指定类型的单例，没有时自动创建（创建函数带有释放句柄）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="handler"></param>
        /// <returns></returns>
        public T GetSingletonWithRelease<T>(Func<Action, T> handler)
        {
            ArgumentValidation.CheckNull(nameof(handler), handler);
            return (T)EnsureGet(typeof(T).FullName, delegate { return handler(ReleaseSingleton<T>); });
        }

        #endregion

        #region 判断是否含有指定键值的对象

        /// <summary>
        /// 判断是否含有指定键值的对象
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Contains(string key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);

            return dictionary.ContainsKey(key);
        }

        #endregion

        #region 释放指定键值的对象

        /// <summary>
        /// 释放指定键值的对象
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public void Release(string key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);

            if (dictionary.TryRemove(key, out var lazyObject))
            {
                if (lazyObject.IsValueCreated)
                {
                    // 如果对象已经被创建，则尝试释放它
                    TryDispose(lazyObject.Value);
                }
            }
        }

        #endregion

        #region 释放指定类型的单例

        /// <summary>
        /// 释放指定类型的单例
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public void ReleaseSingleton(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            Release(type.FullName);
        }

        /// <summary>
        /// 获取指定类型的单例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public void ReleaseSingleton<T>()
        {
            Release(typeof (T).FullName);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public int Count => dictionary.Count;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<string> GetKeys()
        {
            return dictionary.Keys;
        }
        
        #region IDisposable

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 析构函数
        /// </summary>
        ~ConcurrentObjectPool()
        {
            Dispose(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (disposed)
            {
                return;
            }

            if (disposing)
            {
                Logger.Info("Concurrent Object Pool Disposing.");

                // 回收ConcurrentObjectPool
                // 清空字典并尝试释放所有已创建的对象
                foreach (var kvp in dictionary)
                {
                    if (kvp.Value.IsValueCreated)
                    {
                        TryDispose(kvp.Value.Value);
                    }
                }
            }

            disposed = true;
            Logger.Info("Concurrent Object Pool Disposed.");
        }

        #endregion

        #region 内部工具方法

        /// <summary>
        /// 尝试执行回收
        /// </summary>
        /// <param name="target"></param>
        private static void TryDispose(object target)
        {
            IDisposable disposable = target as IDisposable;
            if (disposable != null)
            {
                disposable.Dispose();
            }
        }

        #endregion
    }
}