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
using Ea.Data;
using Ea.Data.Island;
using Ea.Expressive;
using Ea.Json;
using Ea.Web.Batch;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public class EdataBatchProcessingButton<T> : BatchProcessingButton<T> where T : EdataBatchProcessing, new()
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 条件
        /// </summary>
        public Expression Condition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb TaskId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override UrlBuilder GetCreateTaskUrlBuilder()
        {
            UrlBuilder urlBuilder = UrlBuilder.Create<EdataBatchProcessingCreate>(Kernel)
                .Add(EdataBatchProcessingCreate.PARAM_ENTITY, EntityName)
                .AddIfNotNull(EdataBatchProcessingCreate.PARAM_CONDITION, Condition);
            if (TaskId.IsEmpty)
            {
                urlBuilder.Add(EdataBatchProcessingCreate.PARAM_TYPE, typeof(T));
            }
            else
            {
                urlBuilder.Add(EdataBatchProcessingCreate.PARAM_ID, TaskId);
            }
            return urlBuilder;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("6d1a7403-c3be-4111-a3a0-2fbe7c324bfb")] //03741a6dbec31141a3a02fbe7c324bfb
    [QueryString(PARAM_ID, typeof(Comb), false)]
    [QueryString(PARAM_TYPE, typeof(Type), false)]
    [QueryString(PARAM_ENTITY, typeof(string), true)]
    [QueryString(PARAM_CONDITION, typeof(Expression), false)]
    internal sealed class EdataBatchProcessingCreate : BatchProcessingCreate
    {
        /// <summary>
        /// 已有任务Id（仅准备时有效）
        /// </summary>
        public const string PARAM_ID = "id";
        /// <summary>
        /// 任务类型（创建并准备时有效）
        /// </summary>
        public const string PARAM_TYPE = "type";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ENTITY = "entity";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_CONDITION = "condition";


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override BatchProcessingRunInfo Process()
        {
            string entityName = QueryString.Get<string>(PARAM_ENTITY);
            Entity entity = GetEntity(entityName);
            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(entityName);
            Expression condition;
            if (QueryString.TryGet(PARAM_CONDITION, out condition))
            {
                criteria.Add(condition);
            }

            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, false))
            {

                if (entity.HasIdField)
                {
                    // 有Id表
                    criteria.AddSelect(entity.IdField.ToExpression());
                    int itemSize = entity.HasIdField ? 100 : int.MaxValue;
                    Comb taskId;
                    EdataBatchProcessing task;
                    if (QueryString.TryGet(PARAM_ID, out taskId))
                    {
                        // 仅准备
                        task = EdataBatchProcessing.Prepare(RunningContext, taskId, itemSize, criteria);
                    }
                    else
                    {
                        // 创建并准备
                        Type type = QueryString.Get<Type>(PARAM_TYPE);
                        task = EdataBatchProcessing.CreateAndPrepare(RunningContext, type, itemSize, criteria);
                    }

                    return task.RunInfo;
                }
                else
                {
                    // 无Id表
                    Comb taskId;
                    EdataBatchProcessing task;
                    if (QueryString.TryGet(PARAM_ID, out taskId))
                    {
                        // 仅准备
                        task = EdataBatchProcessing.Prepare(RunningContext, taskId, entityName, condition);
                    }
                    else
                    {
                        // 创建并准备
                        Type type = QueryString.Get<Type>(PARAM_TYPE);
                        task = EdataBatchProcessing.CreateAndPrepare(RunningContext, type, entityName, condition);
                    }

                    return task.RunInfo;
                }
            }
        }
    }
}
