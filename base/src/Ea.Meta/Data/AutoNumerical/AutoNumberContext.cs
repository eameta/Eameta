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
using System.Text;
using System.Threading;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class AutoNumberContext
    {
        private readonly AutoNumber autoNumber;
        private readonly AutoNumberContextBentitySpec bentitySpec;
        private readonly Edata data;
        private readonly Comb dataId;
        private readonly string countingReference;
        private readonly DateTime referenceTime;

        private long dbCounter;
        private long currentCounter;

        private readonly string cacheKey;
        private readonly object _lock = new object();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="autoNumber"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        internal AutoNumberContext(AutoNumber autoNumber, AutoNumberContextBentitySpec bentitySpec, Edata data)
        {
            this.autoNumber = autoNumber;
            this.bentitySpec = bentitySpec;
            this.data = data;

            dataId = data.Id;
            countingReference = data.GetString(bentitySpec.CountingReferenceBfield.EntityFieldName);
            referenceTime = data.GetDateTime(bentitySpec.ReferenceTimeBfield.EntityField);
            dbCounter = data.GetInt64(bentitySpec.CountingBfield.Name);
            currentCounter = dbCounter;

            cacheKey = BuildCacheKey(autoNumber, countingReference);
        }

        /// <summary>
        /// 自动编号
        /// </summary>
        public AutoNumber AutoNumber
        {
            get { return autoNumber; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DataId
        {
            get { return dataId; }
        }

        /// <summary>
        /// 计数参考
        /// </summary>
        public string CountingReference
        {
            get { return countingReference; }
        }

        /// <summary>
        /// 参考时间（用于判断失效过期的上下文）
        /// </summary>
        public DateTime ReferenceTime
        {
            get { return referenceTime; }
        }

        /// <summary>
        /// 当前计数器值
        /// </summary>
        public long CurrentCounter
        {
            get => currentCounter;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CacheKey
        {
            get => cacheKey;
        }

        /// <summary>
        /// 获取下一计数
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public long Next(IRunningContext runningContext)
        {
            while (true)
            {
                // --- 尝试从内存获取 ---
                lock (_lock)
                {
                    // 如果内存中还有号（CurrentMax < DbMax），直接分配
                    if (currentCounter < dbCounter)
                    {
                        return Interlocked.Increment(ref currentCounter);
                    }
                }

                // --- 内存号用尽，需要去数据库“进货” ---
                // 注意：这里不能加 _lock，否则进货期间会阻塞所有读请求
                // 采用“双重检查锁”模式，或者让多个线程竞争去数据库更新
                if (TryAcquireNewRange(runningContext))
                {
                    // 进货成功，回到阶段一重新尝试分配
                    continue;
                }

                // 如果进货失败（极少见，如数据库死锁），稍作等待后重试
                Thread.Sleep(10);
            }
        }

        /// <summary>
        /// 去数据库获取新号段（原子更新）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private bool TryAcquireNewRange(IRunningContext runningContext)
        {
            Edata clone = data.Clone();
            long newCounter = dbCounter + autoNumber.Step;
            clone[bentitySpec.CountingBfield.EntityFieldName] = newCounter;

            try
            {
                IDao dao = runningContext.Actuator<IDao>();
                if (dao.Update(clone) == 1)
                {
                    lock (_lock)
                    {
                        data[bentitySpec.CountingBfield.EntityFieldName] = newCounter;
                        dbCounter = newCounter;
                    }
                    // 获取号段成功
                    return true;
                }
            }
            catch(Exception)
            {
                // 获取号段失败
                return false;
            }

            return false;
        }

        #region 工具类

        /// <summary>
        /// 
        /// </summary>
        /// <param name="autoNumber"></param>
        /// <param name="countingReference"></param>
        /// <returns></returns>
        internal static string BuildCacheKey(AutoNumber autoNumber, string countingReference)
        {
            return BuildKey(Plain.Serialize(autoNumber.Bfield.Id), countingReference);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keySegments"></param>
        /// <returns></returns>
        public static string BuildKey(params string[] keySegments)
        {
            return string.Join(":", keySegments);
        }

        #endregion
    }
}
