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

using Ea.Authorization;
using Ea.Concurrent;
using Ea.Meta;
using System;
using System.Net;
using System.Threading;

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
        private readonly PerformanceTracer performance = new PerformanceTracer();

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
        /// 操作者账号标识（无 Principal 的场景，如后台任务）
        /// </summary>
        public string UserKey
        {
            get;
            set;
        } = string.Empty;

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
        /// 性能日志采集器（Activity 方式，每次 trace 批量输出多条 span 记录）
        /// </summary>
        public PerformanceTracer Timeconsuming
        {
            get { return performance; }
        }

        #region 当前线程存储的日志上下文

        private static readonly AsyncLocal<LogContext> _current = new AsyncLocal<LogContext>();

        /// <summary>
        /// 获取当前日志上下文
        /// </summary>
        public static LogContext Current
        {
            get
            {
                var logContext = _current.Value;
                if (logContext == null)
                {
                    logContext = new LogContext();
                    _current.Value = logContext;
                }
                return logContext;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static void Clear()
        {
            _current.Value = null;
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
        [Obsolete]
        public static bool IsPerformanceEnabled
        {
            get { return !Current.IsUnderLogging; }
        }

        #endregion
    }
}
