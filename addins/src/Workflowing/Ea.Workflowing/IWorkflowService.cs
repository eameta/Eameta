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
