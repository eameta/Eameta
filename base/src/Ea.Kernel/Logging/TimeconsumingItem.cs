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
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 耗时记录项
    /// </summary>
    public sealed class TimeconsumingItem
    {
        long? elapsedTicks;

        /// <summary>
        /// 标识
        /// </summary>
        public int Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] Tags
        {
            get;
            set;
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment
        {
            get;
            set;
        }

        /// <summary>
        /// 上级项标识
        /// </summary>
        public int ParentId
        {
            get;
            set;
        }

        /// <summary>
        /// 层级
        /// </summary>
        public int Level
        {
            get;
            set;
        }

        /// <summary>
        /// 开始时间，用Stopwatch.GetTimestamp()获取
        /// </summary>
        public long Start
        {
            get;
            set;
        }

        /// <summary>
        /// 结束时间，用Stopwatch.GetTimestamp()获取
        /// </summary>
        public long End
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        internal long ElapsedTicks
        {
            get { return ((long?)(elapsedTicks ??= StopwatchUtil.ToTicks(Start, End))).Value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="zero"></param>
        /// <param name="idDigitCount"></param>
        /// <param name="builder"></param>
        internal void WriteTo(long zero, int idDigitCount, StringBuilder builder)
        {
            builder.Append(Id.ToString().PadLeft(idDigitCount, '0')).Append(' ').Append(new string(' ', Level * 4))
                .Append(Formatter.TimeSecond(new TimeSpan(Start - zero)))
                .Append(' ').Append(Formatter.TimeSpan(new TimeSpan(ElapsedTicks), TimeUnit.Microsecond, 0))
                .Append(' ').Append(CUtil.Join(Tags, Formatter.COMMA))
                .Append(' ').Append('"').Append(Comment).Append('"');
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stack"></param>
        /// <param name="zero"></param>
        /// <param name="jsonStack"></param>
        internal void WriteTo(Stack<TimeconsumingItem> stack, Stack<JsonDictionary> jsonStack, long zero, int levelOffset)
        {
            JsonDictionary line = new JsonDictionary();

            JsonArray data = new JsonArray()
                .Add(Id)
                // 本步开始时刻
                .Add(Formatter.TimeSecond(new TimeSpan(Start - zero)))
                // 本步耗时
                .Add(ElapsedTicks)
                .Add(Formatter.TimeSpan(new TimeSpan(ElapsedTicks), TimeUnit.Microsecond, 0))
                // 标签
                .Add(Comment)
                // 层级
                .Add(Level + levelOffset);

            line.Add("text", CUtil.Join(Tags, Formatter.COMMA)).Add("data", data);

            if (stack.Count == 0)
            {
                // 首个节点
                AddChildren(jsonStack.Peek(), line);
                stack.Push(this);
                line.Add("id", new JsonArray().Add(0L));
                jsonStack.Push(line);
                return;
            }

            TimeconsumingItem previous = stack.Peek();

            if (previous.Level < Level)
            {
                // 当前层级大于上一层级
                // 直接加入即可
                JsonDictionary parent = jsonStack.Peek();
                AddChildren(parent, line);
                stack.Push(this);
                line.Add("id", parent.Get<JsonArray>("id").Clone().As<JsonArray>().Add(0L));
                jsonStack.Push(line);
                return;
            }

            if (previous.Level > Level)
            {
                // 当前层级小于上一层级
                // 退到层级相等为止
                do
                {
                    stack.Pop();
                    jsonStack.Pop();
                    previous = stack.Peek();
                } while (previous.Level > Level);
            }

            // 平级：去掉，找上级，加自己
            stack.Pop();
            JsonDictionary brother = jsonStack.Pop();
            AddChildren(jsonStack.Peek(), line);
            stack.Push(this);
            JsonArray brotherId = brother.Get<JsonArray>("id").Clone().As<JsonArray>();
            brotherId[^1] = new JsonValue((long)brotherId[^1].As<JsonValue>().Value + 1);
            line.Add("id", brotherId);
            jsonStack.Push(line);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        private static void AddChildren(JsonDictionary parent, JsonDictionary current)
        {
            JsonArray children;
            if (!parent.TryGet("nodes", out children))
            {
                parent.Add("nodes", children = new JsonArray());
            }
            children.Add(current);
        }
    }
}
