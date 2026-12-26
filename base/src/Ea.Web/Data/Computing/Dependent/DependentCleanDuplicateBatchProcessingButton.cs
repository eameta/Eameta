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
using Ea.Data.Computing;
using Ea.Data.Computing.Dependent;
using Ea.Web.Batch;
using Ea.Web.UI;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Computing.Dependent
{
    /// <summary>
    /// 清理依存目标重复数据按钮
    /// </summary>
    public sealed class DependentCleanDuplicateBatchProcessingButton : BatchProcessingButton<DependentCleanDuplicateBatchProcessing>
    {
        /// <summary>
        /// 目标表实体名称
        /// </summary>
        public string EntityName
        {
            get; set;
        }

        /// <summary>
        /// 获取创建任务地址
        /// </summary>
        /// <returns></returns>
        protected override UrlBuilder GetCreateTaskUrlBuilder()
        {
            return UrlBuilder.Create<TaskCreate>(Kernel).Add(TaskCreate.PARAM_ENTITY, EntityName);
        }

        /// <summary>
        /// 渲染前校验目标模型
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            DependentTarget target;
            if (!Service<IBentityComputingService>().TryGetTarget<DependentTarget>(EntityName, out target))
            {
                Visible = false;
                return;
            }
        }

        /// <summary>
        /// 创建清理重复任务处理器
        /// </summary>
        [GuidAttribute("3f8c6b21-9d4a-4e77-b1c2-6a5d8e9f0a13")] //038b6c3f4a9d774eb1c26a5d8e9f0a13
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        internal sealed class TaskCreate : BatchProcessingCreate
        {
            public const string PARAM_ENTITY = "entity";

            /// <summary>
            /// 创建清理重复任务
            /// </summary>
            /// <returns></returns>
            protected override BatchProcessingRunInfo Process()
            {
                string entityName = QueryString.Get<string>(PARAM_ENTITY);
                return DependentCleanDuplicateBatchProcessing.Create(RunningContext, 50, entityName).RunInfo;
            }
        }
    }
}
