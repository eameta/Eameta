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

using Ea.UI;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Ea.Captcha
{
    /// <summary>
    ///  
    /// </summary>
    [Service(typeof(CaptchaCacheService))]
    internal sealed class CaptchaCacheService: AbstractService
    {
        // 缓存最大个数
        private static readonly int CACHE_MAX_NUMBER = 1000;

        private static Timer scheduledExecutor;
        private static int second = 60;

        private readonly ConcurrentDictionary<string, object> cache = new ConcurrentDictionary<string, object>();

        /// <summary>
        /// 
        /// </summary>
        private void Refresh()
        {
            foreach (String key in cache.Keys)
            {
                Exists(key);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expiresInSeconds"></param>
        public void Set(string key, string value, long expiresInSeconds)
        {
            if (cache.Count > CACHE_MAX_NUMBER * 2)
            {
                cache.Clear();
            }
            cache[key] = value;
            if (expiresInSeconds > 0)
            {
                cache[key + "_HoldTime"] = DateTime.Now.Ticks + expiresInSeconds * TimeSpan.TicksPerSecond;//缓存失效时间
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Exists(string key)
        {
            object cacheHoldTimeObj;
            if (!cache.TryGetValue(key + "_HoldTime", out cacheHoldTimeObj))
            {
                return false;
            }

            long cacheHoldTime = (long)cacheHoldTimeObj;
            if (cacheHoldTime < DateTime.Now.Ticks)
            {
                Delete(key);
                return false;
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        public void Delete(string key)
        {
            object value;
            cache.TryRemove(key, out value);
            cache.TryRemove(key + "_HoldTime", out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string Get(string key)
        {
            if (Exists(key))
            {
                return (String)cache[key];
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public long Increment(string key, long val)
        {
            long ret;
            String value = Get(key);
            if (null == value)
            {
                ret = val;
            }
            else
            {
                ret = long.Parse(value) + val;
            }
            Set(key, ret + "", 0);
            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val"></param>
        public void SetExpire(string key, long val)
        {
            cache[key + "_HoldTime"] = DateTime.Now.Ticks + val * TimeSpan.TicksPerSecond;//缓存失效时间
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);

            ImageUtils.CacheImage(null, null, null);

            // 创建并配置定时器
            scheduledExecutor = new Timer(second * 1000); // 转换为毫秒
            scheduledExecutor.Elapsed += delegate (object sender, ElapsedEventArgs e)
            {
                Refresh();
            };
            // 设置初始延迟，等待 10 秒后开始第一次执行
            System.Threading.Thread.Sleep(10 * 1000);
            // 启动定时器
            scheduledExecutor.Start();

            // 注册应用程序退出事件
            AppDomain.CurrentDomain.ProcessExit += delegate (object sender, EventArgs e)
            {
                if (scheduledExecutor != null)
                {
                    Refresh();
                    scheduledExecutor.Stop();
                    scheduledExecutor.Dispose();
                }
            };
        }

    }
}
