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

using Ea.Meta;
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
    public interface IWorkflowService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 获取指定标识的流程定义
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Workflow Get(Comb id);

        /// <summary>
        /// 尝试获取指定标识的流程定义
        /// </summary>
        /// <param name="id"></param>
        /// <param name="workflow"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out Workflow workflow);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="publishingStatus"></param>
        /// <returns></returns>
        ICollection<Workflow> GetAll(WorkflowPublishingStatus publishingStatus);
    }
}
