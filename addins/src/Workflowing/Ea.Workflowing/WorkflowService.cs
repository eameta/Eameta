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
using Ea.Meta;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IWorkflowService), typeof(IBentityService))]
    sealed class WorkflowService : AbstractPrimaryMetaModelService, IWorkflowService
    {
        private Dictionary<Comb, Workflow> dictionary;
        private Dictionary<Comb, WorkflowVersionHistory> versionHistories;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="workflow"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Workflow workflow)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return dictionary.TryGetValue(id, out workflow);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Workflow Get(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="publishingStatus"></param>
        /// <returns></returns>
        public ICollection<Workflow> GetAll(WorkflowPublishingStatus publishingStatus)
        {
            List<Workflow> results = new List<Workflow>();
            if (publishingStatus == WorkflowPublishingStatus.Released)
            {
                foreach (WorkflowVersionHistory history in versionHistories.Values)
                {
                    if (history.Released != null)
                    {
                        results.Add(history.Released);
                    }
                }
            }
            else if (publishingStatus == WorkflowPublishingStatus.Revising)
            {
                foreach (WorkflowVersionHistory history in versionHistories.Values)
                {
                    if (history.Revising != null)
                    {
                        results.Add(history.Revising);
                    }
                }
            }
            else
            {
                foreach (WorkflowVersionHistory history in versionHistories.Values)
                {
                    if (history.Obsolete != null)
                    {
                        results.Add(history.Obsolete);
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="targetStatus"></param>
        /// <returns></returns>
        public Workflow SetPublishingStatus(Comb id, WorkflowPublishingStatus targetStatus)
        {
            Workflow workflow = Get(id);

            switch (workflow.PublishingStatus)
            {
                case WorkflowPublishingStatus.Obsolete:
                    // 已废弃的流程定义可以切换为已发布
                    if (targetStatus == WorkflowPublishingStatus.Released && workflow == workflow.VersionHistory.Obsolete)
                    {
                        workflow.Obsolete = false;
                    }
                    else
                    {
                        throw new NotSupportedException();
                    }
                    break;

                case WorkflowPublishingStatus.Released:
                    // 已发布的流程定义可以切换为修订中或已废弃
                    // 但不能有正在修订的流程
                    if ((targetStatus == WorkflowPublishingStatus.Revising || targetStatus == WorkflowPublishingStatus.Obsolete)
                        && workflow.VersionHistory.Revising == null)
                    {
                        if (targetStatus == WorkflowPublishingStatus.Revising)
                        {
                            workflow.Released = false;
                        }
                        else
                        {
                            workflow.Obsolete = true;
                        }
                    }
                    else
                    {
                        throw new NotSupportedException();
                    }
                    break;

                case WorkflowPublishingStatus.Revising:
                    // 修订中的流程可以切换为已发布
                    if (targetStatus == WorkflowPublishingStatus.Released && workflow == workflow.VersionHistory.Revising)
                    {
                        workflow.Released = true;
                    }
                    else
                    {
                        throw new NotSupportedException();
                    }
                    break;
            }

            return workflow;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            dictionary = new Dictionary<Comb, Workflow>();
            versionHistories = new Dictionary<Comb, WorkflowVersionHistory>();
            int errorCount = 0;

            foreach (Workflow workflow in MetaUtil.GetAllEvery<Workflow>(runningContext, Workflow.META_PATH, MetaSearchDepth.Descendant, true))
            {
                dictionary.Add(workflow.Id, workflow);
                try
                {
                    ((IPrimaryMetaModel)workflow).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        dictionary.Remove(workflow.Id);
                        errorCount++;
                        Logger.Error(workflow, $"Fail to initialize {workflow.GetType()}.", ex);
                        continue;
                    }
                    throw;
                }


                WorkflowVersionHistory history;
                if (!versionHistories.TryGetValue(workflow.OriginalId, out history))
                {
                    versionHistories.Add(workflow.OriginalId, history = new WorkflowVersionHistory(workflow.OriginalId));
                }
                history.Versions.Add(workflow);
            }

            foreach (WorkflowVersionHistory history in versionHistories.Values)
            {
                history.Initialize();
            }

            return errorCount == 0 ? null : $"{errorCount} workflow meta model had error.";
        }
    }
}
