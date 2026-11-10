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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Ea.Diagnostics;

namespace Ea.Logging
{
    /// <summary>
    /// 性能日志采集器：用 System.Diagnostics.Activity 记录层次型耗时，每个 trace 结束时批量输出多条 span 记录。
    /// </summary>
    public sealed class PerformanceTracer
    {
        private const string TAGS_PROPERTY = "Ea:Tags";
        private const string LEVEL_PROPERTY = "Ea:Level";
        private const string PARENT_PROPERTY = "Ea:Parent";

        private static int reportedDisabled;

        private readonly long startTimestamp = Stopwatch.GetTimestamp();

        /// <summary>
        /// 本异步流当前的活动（只保存本采集器创建的 Activity，避免误停框架或第三方的活动）
        /// </summary>
        private readonly AsyncLocal<Activity> current = new AsyncLocal<Activity>();

        /// <summary>
        /// 本 trace 的 span 记录（并行任务共享，所以用并发队列）
        /// </summary>
        private readonly ConcurrentQueue<PerformanceSpan> spans = new ConcurrentQueue<PerformanceSpan>();

        /// <summary>
        /// 采集器创建至今的时长
        /// </summary>
        /// <returns></returns>
        public TimeSpan GetTimeSpan()
        {
            return new TimeSpan(StopwatchUtil.ToTicks(startTimestamp, Stopwatch.GetTimestamp()));
        }

        /// <summary>
        /// 开始计时
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        public void Start(string comment, params string[] tags)
        {
            if (LogContext.Current.IsUnderLogging)
            {
                // 记录日志的流程不再采集，避免递归
                return;
            }

            // 确保 ActivityListener 已注册（避免静态初始化时序导致 StartActivity 返回 null）
            Log.EnsureActivityListener();

            Activity parent = current.Value;
            Activity activity = parent == null
                ? Log.Sources.Ea.StartActivity(comment ?? String.Empty, ActivityKind.Internal, CreateRootContext())
                : Log.Sources.Ea.StartActivity(comment ?? String.Empty, ActivityKind.Internal, parent.Context);

            if (activity == null)
            {
                // 监听器未注册或采样器拒绝，报告一次，避免静默失效
                if (Interlocked.Exchange(ref reportedDisabled, 1) == 0)
                {
                    Log.ReportActivityDisabled();
                }
                return;
            }

            if (tags != null && tags.Length > 0)
            {
                activity.SetCustomProperty(TAGS_PROPERTY, tags);
            }
            activity.SetCustomProperty(LEVEL_PROPERTY, parent == null ? 0 : GetLevel(parent) + 1);
            activity.SetCustomProperty(PARENT_PROPERTY, parent);
            current.Value = activity;

            if (parent == null)
            {
                // 根 span 用 Activity 实际生成的 SpanId 覆盖上下文，
                // 使请求日志与性能日志使用同一个 SpanId（ParentSpanId 在输出时统一置 0）
                LogContext.Current.SpanId = ToInt64(activity.SpanId);
            }
        }

        /// <summary>
        /// 结束计时，返回耗时（Ticks）
        /// </summary>
        /// <returns></returns>
        public long Stop()
        {
            long nowTimestamp = Stopwatch.GetTimestamp();
            Activity activity = current.Value;
            if (activity == null)
            {
                // 异常，没有可结束的活动，返回采集器创建至今的时长（与原实现保持一致）
                return StopwatchUtil.ToTicks(startTimestamp, nowTimestamp);
            }

            try
            {
                activity.Stop();
                current.Value = activity.GetCustomProperty(PARENT_PROPERTY) as Activity;

                if (!LogContext.Current.IsUnderLogging)
                {
                    spans.Enqueue(CreateSpan(activity));
                }
                return activity.Duration.Ticks;
            }
            catch (Exception)
            {
                current.Value = activity.GetCustomProperty(PARENT_PROPERTY) as Activity;
                return StopwatchUtil.ToTicks(startTimestamp, nowTimestamp);
            }
        }

        /// <summary>
        /// 开始且结束计时（仅用于打点时间）
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        public void StartStop(string comment, params string[] tags)
        {
            Start(comment, tags);
            Stop();
        }

        /// <summary>
        /// 取走并清空当前采集到的 span
        /// </summary>
        /// <returns></returns>
        public IReadOnlyList<PerformanceSpan> Take()
        {
            List<PerformanceSpan> result = new List<PerformanceSpan>();
            while (spans.TryDequeue(out PerformanceSpan span))
            {
                result.Add(span);
            }
            return result;
        }

        /// <summary>
        /// 按最小耗时与最大数量筛选 span：
        /// 1. 始终保留根 span；
        /// 2. 保留耗时达到阈值的 span，并补齐其祖先；
        /// 3. 超过上限时保留根 span 与耗时最长的 span，并补齐其祖先；
        /// 4. 按开始时间、SpanId 排序。
        /// </summary>
        /// <param name="source"></param>
        /// <param name="minDurationMs">最小耗时（毫秒），小于等于0表示不筛选</param>
        /// <param name="maxSpans">最大数量，小于等于0表示不限制</param>
        /// <returns></returns>
        public static IReadOnlyList<PerformanceSpan> Filter(IReadOnlyList<PerformanceSpan> source, int minDurationMs, int maxSpans)
        {
            if (source == null || source.Count == 0)
            {
                return Array.Empty<PerformanceSpan>();
            }

            long threshold = minDurationMs > 0 ? (long)minDurationMs * TimeSpan.TicksPerMillisecond : 0L;
            Dictionary<long, PerformanceSpan> byId = new Dictionary<long, PerformanceSpan>(source.Count);
            foreach (PerformanceSpan span in source)
            {
                byId[span.SpanId] = span;
            }

            HashSet<long> keep = new HashSet<long>();
            foreach (PerformanceSpan span in source)
            {
                if (span.Level == 0 || span.DurationTicks >= threshold)
                {
                    AddWithAncestors(span, byId, keep);
                }
            }

            List<PerformanceSpan> result = new List<PerformanceSpan>(keep.Count);
            foreach (PerformanceSpan span in source)
            {
                if (keep.Contains(span.SpanId))
                {
                    result.Add(span);
                }
            }
            Sort(result);

            if (maxSpans > 0 && result.Count > maxSpans)
            {
                List<PerformanceSpan> roots = new List<PerformanceSpan>();
                List<PerformanceSpan> others = new List<PerformanceSpan>();
                foreach (PerformanceSpan span in result)
                {
                    (span.Level == 0 ? roots : others).Add(span);
                }
                others.Sort((span1, span2) => span2.DurationTicks.CompareTo(span1.DurationTicks));

                HashSet<long> allowed = new HashSet<long>();
                foreach (PerformanceSpan span in roots)
                {
                    allowed.Add(span.SpanId);
                }
                int remaining = Math.Max(0, maxSpans - roots.Count);
                for (int i = 0; i < others.Count && remaining > 0; i++)
                {
                    if (AddWithAncestors(others[i], byId, allowed))
                    {
                        remaining--;
                    }
                }

                List<PerformanceSpan> limited = new List<PerformanceSpan>(allowed.Count);
                foreach (PerformanceSpan span in result)
                {
                    if (allowed.Contains(span.SpanId))
                    {
                        limited.Add(span);
                    }
                }
                Sort(limited);
                result = limited;
            }

            return result;
        }

        /// <summary>
        /// 把当前 span 及其祖先加入集合，返回是否新增了当前 span
        /// </summary>
        /// <param name="span"></param>
        /// <param name="byId"></param>
        /// <param name="keep"></param>
        /// <returns></returns>
        private static bool AddWithAncestors(PerformanceSpan span, Dictionary<long, PerformanceSpan> byId, HashSet<long> keep)
        {
            bool added = false;
            PerformanceSpan item = span;
            while (item != null)
            {
                if (!keep.Add(item.SpanId))
                {
                    break;
                }
                if (item == span)
                {
                    added = true;
                }
                if (item.Level == 0)
                {
                    break;
                }
                byId.TryGetValue(item.ParentSpanId, out item);
            }
            return added;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="spans"></param>
        private static void Sort(List<PerformanceSpan> spans)
        {
            spans.Sort(delegate (PerformanceSpan span1, PerformanceSpan span2)
            {
                int result = span1.StartTicks.CompareTo(span2.StartTicks);
                return result != 0 ? result : span1.SpanId.CompareTo(span2.SpanId);
            });
        }

        /// <summary>
        /// 用当前日志上下文的 TraceId/SpanId 构造根活动上下文，保证性能日志与请求日志使用同一个 TraceId
        /// </summary>
        /// <returns></returns>
        private static ActivityContext CreateRootContext()
        {
            LogContext context = LogContext.Current;
            if (context.TraceId.IsEmpty)
            {
                context.TraceId = TraceIdManager.Instance.Next();
            }

            long spanId = context.SpanId;
            if (spanId == 0L)
            {
                spanId = SpanIdManager.Instance.Next();
                context.SpanId = spanId;
            }

            return new ActivityContext(
                ActivityTraceId.CreateFromBytes(context.TraceId.ToByteArray()),
                ActivitySpanId.CreateFromBytes(BitConverter.GetBytes(spanId)),
                ActivityTraceFlags.Recorded);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activity"></param>
        /// <returns></returns>
        private static PerformanceSpan CreateSpan(Activity activity)
        {
            int level = GetLevel(activity);
            byte[] traceBytes = new byte[16];
            activity.TraceId.CopyTo(traceBytes);
            return new PerformanceSpan()
            {
                // 用 Activity 的 TraceId（根活动由 LogContext.TraceId 构造），保证同一棵活动树的记录使用同一个 TraceId
                TraceId = Comb.FromByteArray(traceBytes),
                SpanId = ToInt64(activity.SpanId),
                // 根 span 的 ParentSpanId 统一为 0（根活动的父上下文只是用于复用 TraceId）
                ParentSpanId = level > 0 && activity.ParentSpanId != default ? ToInt64(activity.ParentSpanId) : 0L,
                Comment = activity.DisplayName,
                Tags = activity.GetCustomProperty(TAGS_PROPERTY) as string[],
                StartTicks = activity.StartTimeUtc.ToLocalTime().Ticks,
                DurationTicks = activity.Duration.Ticks,
                Level = level,
                ThreadName = Thread.CurrentThread.Name ?? String.Empty
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activity"></param>
        /// <returns></returns>
        private static int GetLevel(Activity activity)
        {
            return activity.GetCustomProperty(LEVEL_PROPERTY) is int level ? level : 0;
        }

        /// <summary>
        /// ActivitySpanId（8字节）转 long
        /// </summary>
        /// <param name="spanId"></param>
        /// <returns></returns>
        internal static long ToInt64(ActivitySpanId spanId)
        {
            Span<byte> bytes = stackalloc byte[8];
            spanId.CopyTo(bytes);
            return BitConverter.ToInt64(bytes);
        }
    }
}
