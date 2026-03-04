using Ea.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [EnumText]
    [GuidAttribute("071b9103-f902-4d3a-ae0e-331f1d000ae3")] //03911b0702f93a4dae0e331f1d000ae3
    public enum WorkflowUsualText
    {
        /// <summary>
        /// 节点
        /// </summary>
        Activities,
        /// <summary>
        /// 分派
        /// </summary>
        ActivityAllocate,
        /// <summary>
        /// 抄送
        /// </summary>
        ActivityCc,
        /// <summary>
        /// 完成
        /// </summary>
        ActivityComplete,
        /// <summary>
        /// 主办
        /// </summary>
        ActivityExecute,
        /// <summary>
        /// 仅保存
        /// </summary>
        ActivitySaveOnly,
        /// <summary>
        /// 后加签
        /// </summary>
        AddPostManualActivity,
        /// <summary>
        /// 前加签
        /// </summary>
        AddPreManualActivity,
        /// <summary>
        /// 办理设置
        /// </summary>
        DoingOptions,
        /// <summary>
        /// 审批设置
        /// </summary>
        ExecutingOptions,
        /// <summary>
        /// 运行过程
        /// </summary>
        RunProcessing,
        /// <summary>
        /// 工作项
        /// </summary>
        WorkItems
    }
}
