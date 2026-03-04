using Ea.Expressive;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    sealed class AutoNumberContextManager
    {
        private readonly AutoNumber autoNumber;
        private readonly ConcurrentDictionary<string, AutoNumberContext> cache = new ConcurrentDictionary<string, AutoNumberContext>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="autoNumber"></param>
        public AutoNumberContextManager(AutoNumber autoNumber)
        {
            this.autoNumber = autoNumber;
        }

        /// <summary>
        /// 
        /// </summary>
        public AutoNumber AutoNumber
        {
            get { return autoNumber; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="countingReference"></param>
        /// <param name="referenceTime"></param>
        /// <returns></returns>
        public AutoNumberContext GetContext(IRunningContext runningContext, string countingReference, DateTime referenceTime)
        {
            string cacheKey = AutoNumberContext.BuildCacheKey(autoNumber, countingReference);

            AutoNumberContext context;
            if (cache.TryGetValue(cacheKey, out context))
            {
                return context;
            }

            return cache.GetOrAdd(cacheKey, new CreationWrapper(runningContext, autoNumber, countingReference, referenceTime).Create);
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class CreationWrapper
        {
            private readonly IRunningContext runningContext;
            AutoNumber autoNumber;
            string countingReference;
            DateTime referenceTime;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="autoNumber"></param>
            /// <param name="countingReference"></param>
            /// <param name="referenceTime"></param>
            public CreationWrapper(IRunningContext runningContext, AutoNumber autoNumber, string countingReference, DateTime referenceTime)
            {
                this.runningContext = runningContext;
                this.autoNumber = autoNumber;
                this.countingReference = countingReference;
                this.referenceTime = referenceTime;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="cacheKey"></param>
            /// <returns></returns>
            public AutoNumberContext Create(string cacheKey)
            {
                DateTime referenceMaxTime = autoNumber.GetMaxReferenceTime(referenceTime);
                AutoNumberContextBentitySpec bentitySpec = BentitySpec.Get<AutoNumberContextBentitySpec>(runningContext);

                AutoNumberContext context;
                try
                {
                    using (ITransactionalRunningContext trc = runningContext.BeginTransaction("加载或创建自动编号上下文。"))
                    {
                        context = LoadOrNew(trc, referenceMaxTime, bentitySpec);
                        trc.CommitTransaction();
                    }
                }
                catch(Exception ex)
                {
                    // 可能产生并发冲突，所以
                    using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"加载或创建自动编号上下文（重试）：{ex.Message}。"))
                    {
                        context = LoadOrNew(trc, referenceMaxTime, bentitySpec);
                        trc.CommitTransaction();
                    }
                }
                return context;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="trc"></param>
            /// <param name="referenceMaxTime"></param>
            /// <param name="bentitySpec"></param>
            /// <returns></returns>
            private AutoNumberContext LoadOrNew(ITransactionalRunningContext trc, DateTime referenceMaxTime, AutoNumberContextBentitySpec bentitySpec)
            {
                lock (autoNumber)
                {
                    IDao dao = trc.Actuator<IDao>();
                    Edata data = dao.CreateCriteria(bentitySpec.EntityName)
                        .Add(VariableExpression.Eq(bentitySpec.AutoNumberBfield.EntityFieldName, autoNumber.Bfield.Id))
                        .Add(VariableExpression.Eq(bentitySpec.CountingReferenceBfield.EntityFieldName, countingReference))
                        .UniqueResult();

                    if (data == null)
                    {
                        data = bentitySpec.Bentity.CreateNew(trc);
                        data[bentitySpec.AutoNumberBfield.EntityFieldName] = autoNumber.Bfield.Id;
                        data[bentitySpec.CountingReferenceBfield.EntityFieldName] = countingReference;
                        data[bentitySpec.ReferenceTimeBfield.EntityFieldName] = referenceMaxTime;
                        dao.Save(data);
                    }

                    return new AutoNumberContext(autoNumber, data.Id, countingReference, data.GetDateTime(bentitySpec.ReferenceTimeBfield.EntityField));
                }
            }
        }
    }
}
