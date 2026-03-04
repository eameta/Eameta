using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal static class ManualActivityExtensions
    {
        /// <summary>
        /// 获取节点的数据布局，根据设置依次降级
        /// </summary>
        /// <param name="manualActivity"></param>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SnippetPresence GetDataPresence4Executing(this ManualActivity manualActivity, IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (!manualActivity.IsSpeicalPresence)
            {
                // 无特殊布局时，采用流程的执行用布局
                return manualActivity.Parent.GetDataPresence4Executing(runningContext);
            }

            SnippetPresenceKey presenceKey = new SnippetPresenceKey(manualActivity.Id);
            Presence snippetPresence;
            if (!presenceKey.TryGet(runningContext, out snippetPresence))
            {
                // 生成执行用布局
                snippetPresence = manualActivity.Parent.CreatePresence(runningContext, presenceKey, manualActivity.DisplayName.Get(runningContext));
            }

            return (SnippetPresence)snippetPresence;
        }
    }
}
