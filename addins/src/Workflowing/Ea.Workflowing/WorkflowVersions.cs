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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WorkflowVersions: IEnumerable<Workflow>
    {
        private readonly WorkflowVersionHistory owner;
        private readonly Dictionary<Comb, Workflow> dictionary = new Dictionary<Comb, Workflow>();
        private readonly Dictionary<int, Workflow> dictionaryByVersion = new Dictionary<int, Workflow>();
        private readonly List<Workflow> list = new List<Workflow>();

        /// <summary>
        /// 流程版本管理集合
        /// </summary>
        /// <param name="owner"></param>
        internal WorkflowVersions(WorkflowVersionHistory owner)
        {
            Debug.Assert(owner != null);
            this.owner = owner;
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="workflow"></param>
        internal void Add(Workflow workflow)
        {
            Debug.Assert(workflow.OriginalId == owner.OriginalId);

            dictionaryByVersion.Add(workflow.Version, workflow);
            dictionary.Add(workflow.Id, workflow);
            list.Add(workflow);
            workflow.VersionHistory = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Initialize()
        {
            list.Sort((workflow1, workflow2) => Comparer<int>.Default.Compare(workflow1.Version, workflow2.Version));

            Workflow last = list.Last<Workflow>();
            if (last.Obsolete)
            {
                // 废弃全部版本的流程
                list.ForEach(workflow => workflow.PublishingStatus = WorkflowPublishingStatus.Obsolete);
                owner.Obsolete = last;
            }
            else if (last.Released)
            {
                // 最新版发布，其余版本废弃
                list.ForEach(workflow => workflow.PublishingStatus = workflow == last ? WorkflowPublishingStatus.Released : WorkflowPublishingStatus.Obsolete);
                owner.Released = last;
            }
            else
            {
                // 最新版修订、上一版发布，其余版本废弃
                Workflow previous = list.FindLast(workflow => workflow != last);
                if (previous != null)
                {
                    list.ForEach(workflow =>
                    {
                        if (workflow == last)
                        {
                            workflow.PublishingStatus = WorkflowPublishingStatus.Revising;
                        }
                        else if (workflow == previous)
                        {
                            workflow.PublishingStatus = WorkflowPublishingStatus.Revising;
                        }
                        else
                        {
                            // 其余版本废弃
                            workflow.PublishingStatus = WorkflowPublishingStatus.Obsolete;
                        }
                    });
                    owner.Released = previous;
                }
                last.PublishingStatus = WorkflowPublishingStatus.Revising;
                owner.Revising = last;
            }
        }

        #region IEnumerable<Workflow> 成员

        IEnumerator<Workflow> IEnumerable<Workflow>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion
    }
}

