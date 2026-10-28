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
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 表标量缓存。
    /// 缓存标量的值；被侦听的数据发生变化时清掉缓存，并唤醒正在等待的订阅者（表标量的 SSE 连接），由它们各自重算。
    /// 只在当前进程内有效：多实例部署时，一个实例上的数据变化不会通知到另一个实例上的连接，
    /// 这种情形下仍靠订阅端的超时兜底（见 SseController）保证最终一致。
    /// </summary>
    public sealed class BentityScalarCacheService
    {
        /// <summary>
        /// 进程内唯一实例
        /// </summary>
        public static readonly BentityScalarCacheService Instance = new BentityScalarCacheService();

        private readonly object syncRoot = new object();

        // 普通标量：一个标量一个值
        private readonly Dictionary<Comb, string> values = new Dictionary<Comb, string>();

        // 用户型标量：一个标量按登录人分别缓存
        private readonly Dictionary<Comb, Dictionary<DataKey, string>> userValues = new Dictionary<Comb, Dictionary<DataKey, string>>();

        // 每个标量的变化序号，订阅者用它判断"我算完值之后是不是又变了"
        private readonly Dictionary<Comb, long> versions = new Dictionary<Comb, long>();

        // 等待中的订阅者共用一个信号，一次变化唤醒全部
        private readonly Dictionary<Comb, TaskCompletionSource<bool>> signals = new Dictionary<Comb, TaskCompletionSource<bool>>();

        // 只允许通过 Instance 使用；留 internal 是为了单元测试能造独立实例
        internal BentityScalarCacheService()
        {
        }

        /// <summary>
        /// 取缓存的值
        /// </summary>
        /// <param name="bentityScalarId">表标量编号</param>
        /// <param name="userKey">用户型标量传登录人键，普通标量传空</param>
        /// <param name="value">缓存的值</param>
        /// <returns>是否命中缓存</returns>
        public bool TryGet(Comb bentityScalarId, DataKey? userKey, out string value)
        {
            lock (syncRoot)
            {
                if (userKey.HasValue)
                {
                    if (userValues.TryGetValue(bentityScalarId, out Dictionary<DataKey, string> userDict))
                    {
                        return userDict.TryGetValue(userKey.Value, out value);
                    }

                    value = null;
                    return false;
                }

                return values.TryGetValue(bentityScalarId, out value);
            }
        }

        /// <summary>
        /// 存缓存的值
        /// </summary>
        /// <param name="bentityScalarId">表标量编号</param>
        /// <param name="userKey">用户型标量传登录人键，普通标量传空</param>
        /// <param name="value">值</param>
        public void Set(Comb bentityScalarId, DataKey? userKey, string value)
        {
            lock (syncRoot)
            {
                if (userKey.HasValue)
                {
                    if (!userValues.TryGetValue(bentityScalarId, out Dictionary<DataKey, string> userDict))
                    {
                        userDict = new Dictionary<DataKey, string>();
                        userValues.Add(bentityScalarId, userDict);
                    }

                    userDict[userKey.Value] = value;
                }
                else
                {
                    values[bentityScalarId] = value;
                }
            }
        }

        /// <summary>
        /// 当前变化序号
        /// </summary>
        /// <param name="bentityScalarId">表标量编号</param>
        /// <returns></returns>
        public long GetVersion(Comb bentityScalarId)
        {
            lock (syncRoot)
            {
                return versions.TryGetValue(bentityScalarId, out long version) ? version : 0;
            }
        }

        /// <summary>
        /// 释放缓存：被侦听的数据发生变化后调用，清掉缓存并唤醒等待中的订阅者
        /// </summary>
        /// <param name="bentityScalarId">表标量编号</param>
        public void Release(Comb bentityScalarId)
        {
            TaskCompletionSource<bool> signal;

            lock (syncRoot)
            {
                values.Remove(bentityScalarId);

                // 用户型：一次数据变化可能影响任意一个人，判断不了影响谁，整条清掉，由各订阅者重算
                userValues.Remove(bentityScalarId);

                versions.TryGetValue(bentityScalarId, out long version);
                versions[bentityScalarId] = version + 1;

                signals.TryGetValue(bentityScalarId, out signal);
                signals.Remove(bentityScalarId);
            }

            if (signal != null)
            {
                signal.TrySetResult(true);
            }
        }

        /// <summary>
        /// 等待变化
        /// </summary>
        /// <param name="bentityScalarId">表标量编号</param>
        /// <param name="knownVersion">订阅者取值时的变化序号</param>
        /// <param name="timeout">最长等待时间，超时后订阅端应自行重算一次</param>
        /// <param name="cancellationToken"></param>
        /// <returns>期间发生过变化返回真；超时返回假</returns>
        public async Task<bool> WaitForChangeAsync(Comb bentityScalarId, long knownVersion, TimeSpan timeout, CancellationToken cancellationToken)
        {
            Task task;

            lock (syncRoot)
            {
                long currentVersion = versions.TryGetValue(bentityScalarId, out long version) ? version : 0;
                if (currentVersion != knownVersion)
                {
                    // 取值之后又变了，立刻重算
                    return true;
                }

                if (!signals.TryGetValue(bentityScalarId, out TaskCompletionSource<bool> signal))
                {
                    signal = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    signals.Add(bentityScalarId, signal);
                }

                task = signal.Task;
            }

            Task delay = Task.Delay(timeout, cancellationToken);
            Task completed = await Task.WhenAny(task, delay).ConfigureAwait(false);

            if (completed != task)
            {
                lock (syncRoot)
                {
                    // 超时了：如果这个信号还是自己留下的那个，摘掉，免得越积越多
                    if (signals.TryGetValue(bentityScalarId, out TaskCompletionSource<bool> signal) && signal.Task == task)
                    {
                        signals.Remove(bentityScalarId);
                    }
                }

                return false;
            }

            return true;
        }

        /// <summary>
        /// 清空全部缓存并唤醒所有订阅者。配置重新加载时调用
        /// </summary>
        public void Clear()
        {
            List<TaskCompletionSource<bool>> pending;

            lock (syncRoot)
            {
                values.Clear();
                userValues.Clear();
                pending = new List<TaskCompletionSource<bool>>(signals.Values);
                signals.Clear();
            }

            foreach (TaskCompletionSource<bool> signal in pending)
            {
                signal.TrySetResult(true);
            }
        }
    }
}
