using Ea.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class AutoNumberContext
    {
        private readonly AutoNumber autoNumber;
        private readonly Comb dataId;
        private readonly string countingReference;
        private readonly DateTime referenceTime;

        private readonly string cacheKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="autoNumber"></param>
        /// <param name="dataId"></param>
        /// <param name="countingReference"></param>
        /// <param name="referenceTime"></param>
        internal AutoNumberContext(AutoNumber autoNumber, Comb dataId, string countingReference, DateTime referenceTime)
        {
            this.autoNumber = autoNumber;
            this.dataId = dataId;
            this.countingReference = countingReference;
            this.referenceTime = referenceTime;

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
        /// 计数器增加一，并返回
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public long Increase(IRunningContext runningContext)
        {
            AutoNumberContextBentitySpec bentitySpec = BentitySpec.Get<AutoNumberContextBentitySpec>(runningContext);
            lock (this)
            {
                /*
                 * 考虑去掉锁，因为数据库本身就有锁。用Counting的版本对比
                 */
                using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"自动编号计数器累加：{DataId}。"))
                {
                    Edata data = Inquiry.Get(trc, bentitySpec.EntityName, DataId);
                    long counting = data.GetInt64(bentitySpec.CountingBfield.EntityFieldName);
                    counting++;
                    data[bentitySpec.CountingBfield.EntityFieldName] = counting;
                    trc.Actuator<IDao>().Save(data);
                    trc.CommitTransaction();
                    return counting;
                }
            }
        }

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

    }
}
