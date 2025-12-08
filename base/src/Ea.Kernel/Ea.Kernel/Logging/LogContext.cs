using Ea.Concurrent;
using Ea.Meta;
using System;
using System.Net;

namespace Ea.Logging
{
    /// <summary>
    /// 日志上下文，为日志提供补充信息
    /// </summary>
    public sealed class LogContext
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PROPERTY_IS_IGNORE_DEBUG = "IsDebugIgnore";
        /// <summary>
        /// 
        /// </summary>
        public const string PROPERTY_IS_IGNORE_INFO = "IsInfoIgnore";

        private readonly long threadRunId = DateTimeUtil.PreciseNow().Ticks;
        private readonly LogTimeconsuming timeconsuming = new LogTimeconsuming();

        private static readonly ConcurrentInt64Counter runningNumberCounter = new ConcurrentInt64Counter(DateTimeUtil.GetTicksFromBirthday());

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static long NextRunningNumber()
        {
            return runningNumberCounter.Increment();
        }

        /// <summary>
        /// 
        /// </summary>
        public long KernelId
        {
            get;
            set;
        }

        /// <summary>
        /// 线程运行标识
        /// </summary>
        public long ThreadRunId
        {
            get { return threadRunId; }
        }

        /// <summary>
        /// 请求开始时间
        /// </summary>
        public DateTime TraceStart
        {
            get;
            set;
        }

        /// <summary>
        /// 跟踪Id，作为分布式系统中的整个链路视图的标识
        /// </summary>
        public Comb TraceId
        {
            get;
            set;
        }

        /// <summary>
        /// 跨度Id，作为分布式系统整个链路中不同服务内部的视图的标识
        /// </summary>
        public long SpanId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public IPAddress IpAddress
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int HttpStatusCode
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ResponderMoldId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ResponderId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moldId"></param>
        /// <param name="id"></param>
        public void SetResponder(Comb moldId, Comb id)
        {
            ResponderMoldId = moldId;
            ResponderId = id;
        }

        /// <summary>
        /// 元数据项存储类型
        /// </summary>
        public MetaStoreType MetaItemStoreType
        {
            get;
            set;
        }

        /// <summary>
        /// 元数据项路径
        /// </summary>
        public string MetaItemPath
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        public void SetMetaItem(MetaItem metaItem)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);
            MetaItemStoreType = metaItem.StoreType;
            MetaItemPath = metaItem.Path;
        }

        /// <summary>
        /// 
        /// </summary>
        public void ClearMetaItem()
        {
            MetaItemStoreType = MetaStoreType.None;
            MetaItemPath = null;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaModelKey MetaModelKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaModelSource MetaModelSource
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <param name="key"></param>
        public void SetMetaModel(MetaModelSource source, MetaModelKey key)
        {
            MetaModelSource = source;
            MetaModelKey = key;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        public void SetMetaModel(IMetaModel model)
        {
            ArgumentValidation.CheckNull(nameof(model), model);
            MetaModelKey = MetaUtil.BuildKey(model);
            MetaModelSource = model.PrimaryModel.MetaModelSource;
        }

        /// <summary>
        /// 
        /// </summary>
        public void ClearMetaModel()
        {
            MetaModelSource = MetaModelSource.None;
            MetaModelKey = null;
        }

        /// <summary>
        /// 是否忽略调试日志
        /// </summary>
        public bool IsDebugIgnore
        {
            get;
            set;
        }

        /// <summary>
        /// 是否忽略信息日志
        /// </summary>
        public bool IsInfoIgnore
        {
            get;
            set;
        }

        /// <summary>
        /// 是否为日志线程（记录及管理日志的线程）
        /// </summary>
        public bool IsUnderLogging
        {
            get;
            set;
        }

        /// <summary>
        /// 是否记录请求日志
        /// </summary>
        public bool IsLogRequest
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsLogRequestBody
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 
        /// </summary>
        public LogTimeconsuming Timeconsuming
        {
            get { return timeconsuming; }
        }

        #region 当前线程存储的日志上下文

        /// <summary>
        /// 获取当前日志上下文
        /// </summary>
        public static LogContext Current
        {
            get
            {
                return CallContext.GetData(nameof(LogContext), () => new LogContext());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal static void SetCurrent(Kernel kernel)
        {
            LogContext current = Current;
            current.KernelId = kernel.StartingTime.Ticks;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernelProperties"></param>
        internal static void SetCurrent(KernelProperties kernelProperties)
        {
            LogContext current = Current;
            current.KernelId = kernelProperties.StartingTime.Ticks;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void SetIsDebugIgnore(bool value)
        {
            Current.IsDebugIgnore = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void SetIsInfoIgnore(bool value)
        {
            Current.IsInfoIgnore = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public static void SetIsUnderLogging(bool value)
        {
            Current.IsUnderLogging = value;
        }

        /// <summary>
        /// 是否启用性能测试
        /// </summary>
        public static bool IsPerformanceEnabled
        {
            get { return !Current.IsUnderLogging; }
        }

        #endregion
    }
}
