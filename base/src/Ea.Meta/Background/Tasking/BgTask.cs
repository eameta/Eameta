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

using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Island;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Background.Tasking
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BgTask
    {
        private Comb id;
        private string comment;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        internal void Load(IRunningContext runningContext, Edata data)
        {
            BgTaskBentitySpec spec = BentitySpec.Get<BgTaskBentitySpec>(runningContext);

            Id = data.Id;
            Comment = data.GetString(spec.CommentBfield.EntityFieldName);

            RunInfo.Id = Id;
            RunInfo.Comment = Comment;
            RunInfo.PrepareStart = data.GetDateTime(spec.PrepareStartBfield.EntityFieldName);
            RunInfo.PrepareEnd = data.GetDateTime(spec.PrepareEndBfield.EntityFieldName);
            RunInfo.Start = data.GetDateTime(spec.StartBfield.EntityFieldName);
            RunInfo.End = data.GetDateTime(spec.EndBfield.EntityFieldName);
            RunInfo.IgnoreItemError = data.GetBoolean(spec.IgnoreItemErrorBfield.EntityFieldName);
            RunInfo.IsError = data.GetBoolean(spec.IsErrorBfield.EntityFieldName);
            RunInfo.ErrorMsg = data.GetString(spec.ErrorMsgBfield.EntityFieldName);
            RunInfo.FirstItem = data.GetComb(spec.FirstItemBfield.EntityFieldName);
            RunInfo.ItemTotal = data.GetInt32(spec.ItemTotalBfield.EntityFieldName);
            RunInfo.CurrentItem = data.GetComb(spec.CurrentItemBfield.EntityFieldName);
            RunInfo.ItemCompletedCount = data.GetInt32(spec.ItemCompletedCountBfield.EntityFieldName);
            RunInfo.ItemFailureCount = data.GetInt32(spec.ItemFailureCountBfield.EntityFieldName);
            LoadImpl(runningContext, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected virtual void LoadImpl(IRunningContext runningContext, Edata data)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get => id;
            set
            {
                id = value;
                RunInfo.Id = value;
            }
        }

        /// <summary>
        /// 备注
        /// </summary>
        [XmlIgnoreValue("")]
        public string Comment
        {
            get => comment;
            set
            {
                comment = value;
                RunInfo.Comment = value;
            }
        }

        /// <summary>
        /// 运行信息
        /// </summary>
        [XmlIgnore]
        public BgTaskRunInfo RunInfo
        {
            get;
        } = new BgTaskRunInfo();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        public void CalculateTimeconsuming(Kernel kernel)
        {
            StringBuilder builder = new StringBuilder();
            if (RunInfo.ItemCompletedCount >= RunInfo.ItemTotal)
            {
                builder.Append("总用时 ").Append(Formatter.TimeSpanWithColon(GetTimeconsuming(RunInfo.End, RunInfo.Start)));
            }
            else
            {
                TimeSpan timeconsuming = GetTimeconsuming(DateTime.Now, RunInfo.Start);
                builder.Append("已用时 ").Append(Formatter.TimeSpanWithColon(timeconsuming));
                if (RunInfo.ItemCompletedCount > 0)
                {
                    TimeSpan rest = new TimeSpan(Convert.ToInt64(Math.Round(timeconsuming.Ticks * (RunInfo.ItemTotal / Convert.ToDecimal(RunInfo.ItemCompletedCount) - 1))));
                    builder.Append("，剩余 ").Append(Formatter.TimeSpanWithColon(rest));
                }
            }
            RunInfo.TimeconsumingBrief = builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt1"></param>
        /// <param name="dt1"></param>
        /// <returns></returns>
        private static TimeSpan GetTimeconsuming(DateTime dt1, DateTime dt2)
        {
            TimeSpan timeSpan = dt1 - dt2;
            if (timeSpan.Ticks < 0)
            {
                return TimeSpan.Zero;
            }
            return timeSpan;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool MoveNext(IRunningContext runningContext)
        {
            if (RunInfo.IsError)
            {
                // 发生错误，不再执行循环
                return false;
            }

            if (RunInfo.ItemTotal == RunInfo.ItemCompletedCount)
            {
                // 已处理完毕， 不需要再循环
                return false;
            }

            // 初始化当前子项
            BgTaskItem taskItem;
            Stopwatch stopwatch = new Stopwatch();
            try
            {
                if (RunInfo.CurrentItem == Comb.Empty)
                {
                    // 用第一个子项
                    RunInfo.CurrentItem = RunInfo.FirstItem;
                    RunInfo.Start = DateTime.Now;
                }
                BgTaskItemBentitySpec itemBentitySpec = BentitySpec.Get<BgTaskItemBentitySpec>(runningContext);
                Edata data = Inquiry.Get(runningContext, itemBentitySpec.EntityName, RunInfo.CurrentItem);
                taskItem = new BgTaskItem(itemBentitySpec, data);
                taskItem.Start = DateTimeUtil.Now();
            }
            catch (Exception ex)
            {
                RunInfo.IsError = true;
                RunInfo.ErrorMsg = ex.Message;
                Save(runningContext);
                throw;
            }

            // 处理当前子项
            try
            {
                stopwatch.Start();
                if (!taskItem.IsEmpty)
                {
                    using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"执行{runningContext.GetString(taskItem.GetType())}：{taskItem.Id}。"))
                    {
                        DealWithItemImpl(runningContext, taskItem);
                        trc.CommitTransaction();
                    }
                }

                RunInfo.CurrentItem = taskItem.Next;
                return RunInfo.CurrentItem != Comb.Empty;
            }
            catch(Exception ex)
            {
                RunInfo.ItemFailureCount++;
                taskItem.IsError = true;
                taskItem.ErrorMsg = ex.Message;

                if (RunInfo.IgnoreItemError)
                {
                    // 继续执行下一片段
                    RunInfo.CurrentItem = taskItem.Next;
                    return RunInfo.CurrentItem != Comb.Empty;
                }
                // 可以抛出异常
                throw;
            }
            finally
            {
                stopwatch.Stop();

                taskItem.End = DateTimeUtil.Now();
                taskItem.IsCompleted = true;
                if (stopwatch.ElapsedMilliseconds < Int32.MaxValue)
                {
                    taskItem.Timeconsuming = Convert.ToInt32(stopwatch.ElapsedMilliseconds);
                }
                else
                {
                    taskItem.Timeconsuming = Int32.MaxValue;
                }
                taskItem.Save(runningContext);

                RunInfo.ItemCompletedCount++;
                if (RunInfo.CurrentItem.IsEmpty)
                {
                    RunInfo.End = DateTimeUtil.Now();
                }
                Save(runningContext);
            }
        }

        /// <summary>
        /// 处理子项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected abstract void DealWithItemImpl(IRunningContext runningContext, BgTaskItem taskItem);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected void Save(IRunningContext runningContext)
        {
            CalculateTimeconsuming(runningContext.Kernel);

            BgTaskBentitySpec spec = BentitySpec.Get<BgTaskBentitySpec>(runningContext);

            Edata data;
            if (!Inquiry.TryGet(runningContext, spec.EntityName, Id, out data))
            {
                data = spec.Bentity.CreateNew(runningContext);
                data.SetId(Id);
            }

            data[spec.CommentBfield.EntityFieldName] = Comment;
            data[spec.SerializationBfield.EntityFieldName] = XmlUtil.Serialize(runningContext.Kernel, this);

            data[spec.PrepareStartBfield.EntityFieldName] = RunInfo.PrepareStart;
            data[spec.PrepareEndBfield.EntityFieldName] = RunInfo.PrepareEnd;
            data[spec.StartBfield.EntityFieldName] = RunInfo.Start;
            data[spec.EndBfield.EntityFieldName] = RunInfo.End;
            data[spec.IgnoreItemErrorBfield.EntityFieldName] = RunInfo.IgnoreItemError;
            data[spec.IsErrorBfield.EntityFieldName] = RunInfo.IsError;
            data[spec.ErrorMsgBfield.EntityFieldName] = RunInfo.ErrorMsg;
            data[spec.FirstItemBfield.EntityFieldName] = RunInfo.FirstItem;
            data[spec.ItemTotalBfield.EntityFieldName] = RunInfo.ItemTotal;
            data[spec.CurrentItemBfield.EntityFieldName] = RunInfo.CurrentItem;
            data[spec.ItemCompletedCountBfield.EntityFieldName] = RunInfo.ItemCompletedCount;
            data[spec.ItemFailureCountBfield.EntityFieldName] = RunInfo.ItemFailureCount;

            EdataCommand.Execute(runningContext, data);
        }
    }
}
