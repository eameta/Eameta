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

using Ea.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 用时记录日志收集器
    /// </summary>
    public sealed class LogTimeconsuming
    {
        private readonly long start;
        private readonly List<TimeconsumingItem> itemList = new List<TimeconsumingItem>();
        private readonly ConcurrentStack<TimeconsumingItem> unendItems = new ConcurrentStack<TimeconsumingItem>();
        private readonly Dictionary<string, TimeconsumingTag> tagDictionary = new Dictionary<string, TimeconsumingTag>();
        private readonly List<Exception> exceptions = new List<Exception>();

        private TimeconsumingItem lastPop;

        /// <summary>
        /// 
        /// </summary>
        public LogTimeconsuming()
        {
            start = Stopwatch.GetTimestamp();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private int GetParentId()
        {
            // TODO: 有并发冲突错误
            if (unendItems.TryPeek(out TimeconsumingItem ti))
            {
                // 并发时ti为null
                return ti.Id;
            }
            return -1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public TimeSpan GetTimeSpan()
        {
            return new TimeSpan(StopwatchUtil.ToTicks(start, Stopwatch.GetTimestamp()));
        }

        /// <summary>
        /// 最近结束的耗时项
        /// </summary>
        public TimeconsumingItem LastPop
        {
            get => lastPop;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="tags"></param>
        public void Start(string comment, params string[] tags)
        {
            TimeconsumingItem item = new TimeconsumingItem()
            {
                Id = itemList.Count,
                Comment = comment,
                Tags = tags,
                ParentId = GetParentId(),
                Level = unendItems.Count,
                Start = Stopwatch.GetTimestamp()
            };
            itemList.Add(item);
            unendItems.Push(item);
        }

        /// <summary>
        /// 返回时长Ticks
        /// </summary>
        /// <returns></returns>
        public long Stop()
        {
            long nowTimestamp = Stopwatch.GetTimestamp();
            try
            {
                TimeconsumingItem item;
                if (!unendItems.TryPop(out item))
                {
                    // 异常，没有弹出项
                    return StopwatchUtil.ToTicks(start, nowTimestamp);
                }

                item.End = nowTimestamp;
                RegisterTag(item);
                lastPop = item;
                return item.ElapsedTicks;
            }
            catch(Exception ex)
            {
                exceptions.Add(ex);
                return StopwatchUtil.ToTicks(start, nowTimestamp);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        private void RegisterTag(TimeconsumingItem item)
        {
            long itemElapsedTicks = item.ElapsedTicks;
            foreach(string tagName in item.Tags)
            {
                TimeconsumingTag tag;
                if (tagDictionary.TryGetValue(tagName, out tag))
                {
                    if (IsIgnore(tag.Name))
                    {
                        continue;
                    }
                    tag.Count++;
                    tag.Total += itemElapsedTicks;
                    if (itemElapsedTicks > tag.MaxOne.ElapsedTicks)
                    {
                        tag.MaxOne = item;
                    }
                }
                else
                {
                    tagDictionary.Add(tagName, tag = new TimeconsumingTag()
                    {
                        Name = tagName,
                        Count = 1,
                        Total = itemElapsedTicks,
                        MaxOne = item,
                        Source = item.Id
                    });
                }
            }
        }

        /// <summary>
        /// 是否忽略该项，如果存在上级同名标签，就忽略
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns></returns>
        private bool IsIgnore(string tagName)
        {
            return unendItems.Any<TimeconsumingItem>(item =>
            {
                return item.Tags.Contains(tagName);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string BuildTags()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("<table class=\"table table-bordered table-hover table-sm\"><tbody>");

            List<TimeconsumingTag> tagList = new List<TimeconsumingTag>(tagDictionary.Values);
            tagList.Sort((tag1, tag2) => { return Comparer<long>.Default.Compare(tag2.Total, tag1.Total); });

            foreach (TimeconsumingTag tag in tagList)
            {
                tag.WriteTo(builder);
                builder.AppendLine();
            }

            return builder.Append("</tbody></table>").ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string BuildAllItems()
        {
            try
            {
                JsonArray root = new JsonArray();
                Stack<TimeconsumingItem> stack = new Stack<TimeconsumingItem>();
                Stack<JsonDictionary> jsonStack = new Stack<JsonDictionary>();
                jsonStack.Push(new JsonDictionary().Add("nodes", root));
                foreach (TimeconsumingItem item in itemList)
                {
                    item.WriteTo(stack, jsonStack, start, 0);
                }
                return root.ToString();
            }
            catch(Exception ex)
            {
                return EaException.MessageAndStack(ex);
            }
        }

        /// <summary>
        /// 组装最近关闭的记录项及子项
        /// </summary>
        /// <returns></returns>
        public string BuildLastItems()
        {
            try
            {
                JsonArray root = new JsonArray();
                if (lastPop == null)
                {
                    return root.ToString();
                }

                Stack<TimeconsumingItem> stack = new Stack<TimeconsumingItem>();
                Stack<JsonDictionary> jsonStack = new Stack<JsonDictionary>();
                jsonStack.Push(new JsonDictionary().Add("nodes", root));
                bool begin = false;
                foreach (TimeconsumingItem item in itemList)
                {
                    if (item == lastPop)
                    {
                        // 正式开始
                        begin = true;
                    }
                    if (begin)
                    {
                        item.WriteTo(stack, jsonStack, start, -lastPop.Level);
                    }
                }
                return root.ToString();
            }
            catch (Exception ex)
            {
                return EaException.MessageAndStack(ex);
            }
        }
    }
}
