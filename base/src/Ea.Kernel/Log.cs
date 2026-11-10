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
using System.Diagnostics;
using System.Threading;
using Ea.Concurrent;
using Ea.Logging;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Log
    {
        private static ILoggerFactory factory;
        private static Exception factoryError;
        private static Exception appenderError;

        #region ActivitySources

        /// <summary>
        /// 
        /// </summary>
        public static class Sources
        {
            /// <summary>
            /// 
            /// </summary>
            public readonly static ActivitySource Ea = new ActivitySource(nameof(Ea));
        }

        /// <summary>
        /// 活动监听器（进程级注册，静态持有，避免被垃圾回收后采集静默失效）
        /// </summary>
        private static readonly ActivityListener activityListener = CreateActivityListener();

        /// <summary>
        /// 显式静态构造函数：保证首次访问任意静态成员前已完成监听器注册
        /// </summary>
        static Log()
        {
            GC.KeepAlive(activityListener);
        }

        /// <summary>
        /// 确保活动监听器已注册（采集器首次 Start 前调用，避免静态初始化时序问题）
        /// </summary>
        internal static void EnsureActivityListener()
        {
            GC.KeepAlive(activityListener);
        }

        /// <summary>
        /// 
        /// </summary>
        private static ActivityListener CreateActivityListener()
        {
            ActivityListener listener = new ActivityListener()
            {
                ShouldListenTo = source => source.Name == nameof(Ea),
                Sample = (ref ActivityCreationOptions<ActivityContext> options) => ActivitySamplingResult.AllDataAndRecorded,
                SampleUsingParentId = (ref ActivityCreationOptions<string> options) => ActivitySamplingResult.AllDataAndRecorded
            };
            ActivitySource.AddActivityListener(listener);
            return listener;
        }

        /// <summary>
        /// 活动采集是否已启用
        /// </summary>
        public static bool IsActivityEnabled
        {
            get { return Sources.Ea.HasListeners(); }
        }

        private static int activityDisabledReported;

        /// <summary>
        /// 报告一次活动采集未启用（避免每次 Start 都抛异常或刷日志）
        /// </summary>
        internal static void ReportActivityDisabled()
        {
            if (Interlocked.Exchange(ref activityDisabledReported, 1) == 0)
            {
                SetAppenderError(new InvalidOperationException(
                    "Activity 采集未启用：未找到 Ea ActivitySource 的监听器，性能日志将不会记录。"));
            }
        }

        #endregion

        /// <summary>
        /// 批量写入当前跟踪的耗时记录（与 Start、Stop 配合使用）
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="eventName"></param>
        public static void Timeconsuming(ILogger logger, string eventName)
        {
            ArgumentValidation.CheckNull(nameof(logger), logger);
            logger.Timeconsuming(eventName);
        }

        #region 获取日志创建器

        /// <summary>
        /// 获取日志创建器
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static ILogger GetLogger(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
#if DEBUG
            Debug.AssertIsNotNull(Factory);
#endif
            return Factory.Create(type);
        }

        /// <summary>
        /// 
        /// </summary>
        public static ILoggerFactory Factory
        {
            get { return ConcurrentInitializer<ILoggerFactory>.EnsureInitialized(ref factory, CreateFactory); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static ILoggerFactory CreateFactory()
        {
            try
            {
                LogProperties properties = EaConfigurationSection.GetCurrent().Log;

                // 采用空白日志记录器
                if (string.IsNullOrEmpty(properties.Factory))
                {
                    return new NullLoggerFactory();
                }

                Type factoryType = Type.GetType(properties.Factory, true);
                return (ILoggerFactory)Activator.CreateInstance(factoryType);
            }
            catch (Exception ex)
            {
                // 以空白日志记录器取代，并记录错误信息。
                // 这样处理是为了避免静态初始化出错，导致看不到详细的错误信息。
                factoryError = ex;
                return new NullLoggerFactory();
            }
        }

        #endregion

        #region 将缓冲中的日志全部写入

        /// <summary>
        /// 将缓冲中的日志全部写入
        /// </summary>
        public static void FlushBuffers()
        {
#if DEBUG
            Debug.AssertIsNotNull(Factory);
#endif
            Factory.FlushBuffers();
        }

        #endregion

        #region 日志记录工厂错误

        /// <summary>
        /// 设置日志记录工厂错误
        /// </summary>
        /// <param name="error"></param>
        public static void SetAppenderError(Exception error)
        {
            appenderError = error;
        }

        /// <summary>
        /// 获取日志记录工厂初始化的错误
        /// </summary>
        /// <returns></returns>
        public static Exception GetError()
        {
            return factoryError ?? appenderError;
        }

        #endregion

        /// <summary>
        /// 是否已关闭日志记录
        /// </summary>
        public static bool IsClosed
        {
            get { return Factory is NullLoggerFactory; }
        }

        #region 获取日志查询接口

        /// <summary>
        /// 获取日志查询接口
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static T GetInquiry<T>(Kernel kernel) where T: ICommonLogInquiry
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<T>(delegate { return CreateInquiry<T>(kernel); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static T CreateInquiry<T>(Kernel kernel) where T : ICommonLogInquiry
        {
            ICollection<T> inquiries = kernel.Extension.CreateInstances<T>();
            if (inquiries.Count == 1)
            {
                return CUtil.First(inquiries);
            }

            if (inquiries.Count == 0)
            {
                throw new LogException(Formatter.String(Resources.Ex_Ea_Log_CreateInquiry_NotImplement, typeof(T)));
            }
            throw new LogException(Formatter.String(Resources.Ex_Ea_Log_CreateInquiry_NotOnlyImplement,
                                                                 typeof(T),
                                                                 CUtil.Join(inquiries, "\n,", inquiry => inquiry.GetType().ToString())));
        }

        #endregion
    }
}