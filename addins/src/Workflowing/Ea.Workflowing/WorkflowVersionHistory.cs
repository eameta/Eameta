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
    public class WorkflowVersionHistory
    {
        /// <summary>
        /// 
        /// </summary>
        internal WorkflowVersionHistory(Comb originalId)
        {
            OriginalId = originalId;
            Versions = new WorkflowVersions(this);
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb OriginalId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public WorkflowVersions Versions
        {
            get;
        }

        /// <summary>
        /// 已发布的流程
        /// </summary>
        public Workflow Released
        {
            get;
            internal set;
        }

        /// <summary>
        /// 修订中的流程
        /// </summary>
        public Workflow Revising
        {
            get;
            internal set;
        }

        /// <summary>
        /// 已废弃的流程（已废弃中的最新版本）
        /// </summary>
        public Workflow Obsolete
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Initialize()
        {
            Versions.Initialize();
        }
    }
}
