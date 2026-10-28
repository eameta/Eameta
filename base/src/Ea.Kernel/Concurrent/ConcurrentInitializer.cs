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

using System.Threading;
using Ea.Properties;

namespace Ea.Concurrent
{
    /// <summary>
    /// 支持并发的初始化器
    /// </summary>
    /// <remarks>
    /// 本初始化器能确保在调用创建器Handler期间目标数据没有被改动过。
    /// </remarks>
    public static class ConcurrentInitializer<T> where T : class
    {
        /// <summary>
        /// 确保数据已初始化
        /// </summary>
        /// <param name="target"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static T EnsureInitialized(ref T target, Func<T> handler)
        {
            ArgumentValidation.CheckNull("handler", handler);

            T local = target;
            if (local != null)
            {
                return local;
            }

            Reset(ref target, handler);
            local = target;
            if (local == null)
            {
                throw new ConcurrentException(Resources.Ex_Ea_Concurrent_ConcurrentInitializer_ThreadConflict);
            }

            return target;
        }

        /// <summary>
        /// 重新设定值
        /// </summary>
        /// <param name="target"></param>
        /// <param name="handler"></param>
        private static void Reset(ref T target, Func<T> handler)
        {
            T old;
            T _new;
            do
            {
                old = target;
                _new = handler();
                if (_new == null)
                {
                    throw new ConcurrentException(Resources.Ex_Ea_Concurrent_ConcurrentInitializer_NewValueIsNull);
                }
            } while (Interlocked.CompareExchange(ref target, _new, old) != old);
        }

        /// <summary>
        /// 重新设定值
        /// </summary>
        /// <param name="target"></param>
        /// <param name="handler"></param>
        /// <param name="arg1"></param>
        private static void Reset<TP1>(ref T target, Func<TP1, T> handler, TP1 arg1)
        {
            T old;
            T _new;
            do
            {
                old = target;
                _new = handler(arg1);
                if (_new == null)
                {
                    throw new ConcurrentException(Resources.Ex_Ea_Concurrent_ConcurrentInitializer_NewValueIsNull);
                }
            } while (Interlocked.CompareExchange(ref target, _new, old) != old);
        }

        /// <summary>
        /// 确保数据已初始化
        /// </summary>
        /// <param name="target"></param>
        /// <param name="handler"></param>
        /// <param name="arg1"></param>
        /// <returns></returns>
        public static T EnsureInitialized<TP1>(ref T target, Func<TP1, T> handler, TP1 arg1)
        {
            ArgumentValidation.CheckNull("handler", handler);

            T local = target;
            if (local != null)
            {
                return local;
            }

            Reset(ref target, handler, arg1);
            local = target;
            if (local == null)
            {
                throw new ConcurrentException(Resources.Ex_Ea_Concurrent_ConcurrentInitializer_ThreadConflict);
            }

            return local;
        }

        /// <summary>
        /// 清空目标数据
        /// </summary>
        /// <param name="target"></param>
        public static void Clear(ref T target)
        {
            T old;
            do
            {
                old = target;
            } while (Interlocked.CompareExchange(ref target, default(T), old) != old);
        }
    }
}