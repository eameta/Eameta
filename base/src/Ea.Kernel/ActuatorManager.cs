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
using System.Collections;
using System.Collections.Generic;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ActuatorManager
    {
        private static readonly object EmptyKey = new object();

        private readonly IRunningContext runningContext;
        private readonly ActuatorFactoryManager factoryManager;

        private readonly List<ITransaction> transactions;
        private readonly Dictionary<Type, Dictionary<object, ActuatorWrapper>> actuators;
        private ActuatorWrapper latestActuatorWrapper;
        private bool enableTransaction;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="factoryManager"></param>
        internal ActuatorManager(IRunningContext runningContext, ActuatorFactoryManager factoryManager)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(factoryManager);
#endif

            this.runningContext = runningContext;
            this.factoryManager = factoryManager;

            transactions = new List<ITransaction>();
            actuators = new Dictionary<Type, Dictionary<object, ActuatorWrapper>>();
        }

        /// <summary>
        /// 启用事务，启用事务之前，应先回收清除掉原来的执行者和事务
        /// </summary>
        internal void EnableTransaction()
        {
#if DEBUG
            Debug.Assert(!enableTransaction);
#endif

            Reload();

            enableTransaction = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="subkey"></param>
        /// <returns></returns>
        public T Get<T>(object subkey)
        {
            Type actuatorType = typeof (T);
            subkey = subkey ?? EmptyKey;
            ActuatorWrapper actuatorWrapper;

            // 记住最后的执行者，提高查询速度
            if (latestActuatorWrapper != null && latestActuatorWrapper.Type == actuatorType && Equals(latestActuatorWrapper.Subkey, subkey))
            {
                return (T) latestActuatorWrapper.Actuator;
            }

            Dictionary<object, ActuatorWrapper> wrappers;
            if (actuators.TryGetValue(actuatorType, out wrappers))
            {
                if (wrappers.TryGetValue(subkey, out actuatorWrapper))
                {
                    return (T)(latestActuatorWrapper = actuatorWrapper).Actuator;
                }
            }

            ITransaction transaction;
            object actuator = factoryManager.Get(actuatorType).Create(runningContext, subkey, enableTransaction, out transaction);

            if (wrappers == null)
            {
                wrappers = new Dictionary<object, ActuatorWrapper>();
                actuators.Add(actuatorType, wrappers);
            }
            wrappers.Add(subkey, actuatorWrapper = new ActuatorWrapper(actuatorType, subkey, actuator));

            if (transaction != null)
            {
                transactions.Add(transaction);
            }

            return (T)(latestActuatorWrapper = actuatorWrapper).Actuator;
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Commit()
        {
#if DEBUG
            Debug.Assert(enableTransaction);
#endif

            if (transactions.Count == 0)
            {
                return;
            }

            foreach (ITransaction transaction in transactions)
            {
                transaction.Commit();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Rollback()
        {
#if DEBUG
            Debug.Assert(enableTransaction);
#endif

            if (transactions.Count == 0)
            {
                return;
            }

            foreach(ITransaction transaction in transactions)
            {
                transaction.Rollback();
            }
        }

        /// <summary>
        /// 重装行为者管理器，当运行上下文切换事务状态时，或释放一些昂贵资源时，都需要清理当前的行为者管理器。
        /// </summary>
        internal void Reload()
        {
            transactions.Clear();

            foreach (Dictionary<object, ActuatorWrapper> wrappers in actuators.Values)
            {
                foreach (ActuatorWrapper wrapper in wrappers.Values)
                {
                    IDisposable disposable = wrapper.Actuator as IDisposable;
                    if (disposable != null)
                    {
                        disposable.Dispose();
                    }
                }
            }
            actuators.Clear();
            latestActuatorWrapper = null;

            enableTransaction = false;
        }

        #region 私有类

        /// <summary>
        /// 
        /// </summary>
        private sealed class ActuatorWrapper
        {
            private readonly Type type;
            private readonly object subkey;
            private readonly object actuator;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="type"></param>
            /// <param name="subkey"></param>
            /// <param name="actuator"></param>
            public ActuatorWrapper(Type type, object subkey, object actuator)
            {
                this.type = type;
                this.subkey = subkey;
                this.actuator = actuator;
            }

            /// <summary>
            /// 
            /// </summary>
            public object Actuator
            {
                get { return actuator; }
            }

            /// <summary>
            /// 
            /// </summary>
            public object Subkey
            {
                get { return subkey; }
            }

            /// <summary>
            /// 
            /// </summary>
            public Type Type
            {
                get { return type; }
            }
        }

        #endregion
    }
}
