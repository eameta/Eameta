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

using Ea.Batch;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// Edata数据相关批处理
    /// </summary>
    public abstract class EdataBatchProcessing: BatchProcessing
    {
        /// <summary>
        /// 
        /// </summary>
        public const string WithoutId = nameof(WithoutId);

        #region 有Id表

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="itemSize"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public static T CreateAndPrepare<T>(IRunningContext runningContext, int itemSize, ICriteria criteria) where T : EdataBatchProcessing, new()
        {
            T task = Create<T>(runningContext, null);
            return (T)Prepare(runningContext, task.Id, itemSize, null, criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskType"></param>
        /// <param name="itemSize"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public static EdataBatchProcessing CreateAndPrepare(IRunningContext runningContext, Type taskType, int itemSize, ICriteria criteria)
        {
            EdataBatchProcessing task = Create<EdataBatchProcessing>(runningContext, taskType, null);
            return Prepare(runningContext, task.Id, itemSize, null, criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="itemSize"></param>
        /// <param name="contentBuild"></param>
        /// <param name="criterias"></param>
        /// <returns></returns>
        protected static T CreateAndPrepare<T>(IRunningContext runningContext, int itemSize, Func<ICriteria, IList<Edata>, string> contentBuild, params ICriteria[] criterias) where T : EdataBatchProcessing, new()
        {
            T task = Create<T>(runningContext, null);
            return (T)Prepare(runningContext, task.Id, itemSize, contentBuild, criterias);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static T Create<T>(IRunningContext runningContext, Action<T> handler) where T: EdataBatchProcessing, new()
        {
            T task = new T();
            task.Id = Comb.NewComb();
            if (handler != null)
            {
                handler(task);
            }
            task.Save(runningContext);
            return task;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskType"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static T Create<T>(IRunningContext runningContext, Type taskType, Action<T> handler) where T : EdataBatchProcessing
        {
            T task = runningContext.Kernel.CreateInstance<T>(taskType);
            task.Id = Comb.NewComb();
            if (handler != null)
            {
                handler(task);
            }
            task.Save(runningContext);
            return task;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskId"></param>
        /// <param name="itemSize"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public static EdataBatchProcessing Prepare(IRunningContext runningContext, Comb taskId, int itemSize, ICriteria criteria)
        {
            return Prepare(runningContext, taskId, itemSize, null, criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskId"></param>
        /// <param name="itemSize"></param>
        /// <param name="contentBuild"></param>
        /// <param name="criterias"></param>
        /// <returns></returns>
        protected static EdataBatchProcessing Prepare(IRunningContext runningContext, Comb taskId, int itemSize, Func<ICriteria, IList<Edata>, string> contentBuild, params ICriteria[] criterias)
        {
            itemSize = Math.Max(itemSize, 1);
            EdataBatchProcessing task = (EdataBatchProcessing)BatchProcessingInquiry.Get(runningContext, taskId);
            task.RunInfo.PrepareStart = DateTimeUtil.NowOffset();
            task.Save(runningContext);

            task = (EdataBatchProcessing)BatchProcessingInquiry.Get(runningContext, task.Id);
            BatchProcessingItemBentitySpec itemBentitySpec = BentitySpec.Get<BatchProcessingItemBentitySpec>(runningContext);

            int itemTotal = 0;
            BatchProcessingItem previousTaskItem = null;
            EdataTable taskItemDataTable = new EdataTable(itemBentitySpec.Bentity.Entity);
            foreach (ICriteria criteria in criterias)
            {
                Inquiry.PageInquiries(runningContext, criteria, itemSize, dataList =>
                {
                    itemTotal++;

                    BatchProcessingItem taskItem = new BatchProcessingItem();
                    taskItem.Id = Comb.NewComb();
                    taskItem.BatchProcessingId = task.Id;
                    taskItem.Ordinal = itemTotal;
                    if (contentBuild != null)
                    {
                        taskItem.Content = contentBuild(criteria, dataList);
                    }
                    else
                    {
                        taskItem.Content = CUtil.Join(dataList, Formatter.COMMA, data => Plain.Serialize(data.DataKey));
                    }

                    if (previousTaskItem != null)
                    {
                        // 第一个之后（不含第一个）的子任务
                        previousTaskItem.Next = taskItem.Id;
                        taskItemDataTable.Add(previousTaskItem.CreateEdate(runningContext));

                        if (taskItemDataTable.Count > 1000)
                        {
                            runningContext.Actuator<IDao>().Insert(taskItemDataTable);
                            taskItemDataTable.Clear();
                        }
                    }
                    else
                    {
                        // 第一个子任务
                        task.RunInfo.FirstItem = taskItem.Id;
                    }

                    previousTaskItem = taskItem;
                });
            }

            if (previousTaskItem != null)
            {
                // 最后一个子任务
                taskItemDataTable.Add(previousTaskItem.CreateEdate(runningContext));
            }
            if (taskItemDataTable.Count > 0)
            {
                runningContext.Actuator<IDao>().Insert(taskItemDataTable);
            }

            task.RunInfo.ItemTotal = itemTotal;
            task.RunInfo.PrepareEnd = DateTimeUtil.NowOffset();
            task.Save(runningContext);

            return task;
        }

        #endregion

        #region 无Id表

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public static T CreateAndPrepare<T>(IRunningContext runningContext, string entityName, Expression condition) where T : EdataBatchProcessing, new()
        {
            T task = Create<T>(runningContext, null);
            return (T)Prepare(runningContext, task.Id, entityName, null, condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskType"></param>
        /// <param name="entityName"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public static EdataBatchProcessing CreateAndPrepare(IRunningContext runningContext, Type taskType, string entityName, Expression condition)
        {
            EdataBatchProcessing task = CreateWithoutId<EdataBatchProcessing>(runningContext, taskType, null);
            return Prepare(runningContext, task.Id, entityName, null, condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static T CreateWithoutId<T>(IRunningContext runningContext, Action<T> handler) where T : EdataBatchProcessing, new()
        {
            T task = new T();
            task.Id = Comb.NewComb();
            if (handler != null)
            {
                handler(task);
            }
            task.Comment = nameof(WithoutId);
            task.Save(runningContext);
            return task;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskType"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static T CreateWithoutId<T>(IRunningContext runningContext, Type taskType, Action<T> handler) where T : EdataBatchProcessing
        {
            T task = runningContext.Kernel.CreateInstance<T>(taskType);
            task.Id = Comb.NewComb();
            if (handler != null)
            {
                handler(task);
            }
            task.Comment = nameof(WithoutId);
            task.Save(runningContext);
            return task;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskId"></param>
        /// <param name="itemSize"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public static EdataBatchProcessing Prepare(IRunningContext runningContext, Comb taskId, string entityName, Expression condition)
        {
            return Prepare(runningContext, taskId, entityName, null, condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskId"></param>
        /// <param name="itemSize"></param>
        /// <param name="contentBuild"></param>
        /// <param name="criterias"></param>
        /// <returns></returns>
        protected static EdataBatchProcessing Prepare(IRunningContext runningContext, Comb taskId, string entityName, Func<string, Expression, string> contentBuild, Expression condition)
        {
            EdataBatchProcessing task = (EdataBatchProcessing)BatchProcessingInquiry.Get(runningContext, taskId);
            task.RunInfo.PrepareStart = DateTimeUtil.NowOffset();
            task.Save(runningContext);

            task = (EdataBatchProcessing)BatchProcessingInquiry.Get(runningContext, task.Id);
            BatchProcessingItemBentitySpec itemBentitySpec = BentitySpec.Get<BatchProcessingItemBentitySpec>(runningContext);

            EdataTable taskItemDataTable = new EdataTable(itemBentitySpec.Bentity.Entity);

            BatchProcessingItem taskItem = new BatchProcessingItem();
            taskItem.Id = Comb.NewComb();
            taskItem.BatchProcessingId = task.Id;
            taskItem.Ordinal = 0;
            if (contentBuild != null)
            {
                taskItem.Content = contentBuild(entityName, condition);
            }
            else
            {
                taskItem.Content = Plain.Serialize(new string[] { entityName, (Expression.IsNullOrEmpty(condition) ? string.Empty : condition.ToString()) });
            }
            // 第一个子任务
            task.RunInfo.FirstItem = taskItem.Id;

            taskItemDataTable.Add(taskItem.CreateEdate(runningContext));
            runningContext.Actuator<IDao>().Insert(taskItemDataTable);

            task.RunInfo.ItemTotal = 1;
            task.RunInfo.PrepareEnd = DateTimeUtil.NowOffset();
            task.Save(runningContext);

            return task;
        }


        #endregion
    }
}
