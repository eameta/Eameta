using Ea.Globalization;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 前加签
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("10ac9c03-d6ba-4fd3-a020-82effdf6de76")] //039cac10bad6d34fa02082effdf6de76
    public sealed class PreManualActivity : AbstractPrePostManualActivity
    {
        /// <summary>
        /// 模版
        /// </summary>
        public static readonly Comb TemplateId = Comb.NewComb("039ce64c21986a46962949865c946f51");

        /// <summary>
        /// 
        /// </summary>
        public override ActivityType Type => ActivityType.PreManual;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override MultilingualText GetDisplayNameCandidate()
        {
            return new ObjectMultilingualText(ActivityType.PreManual);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating"></param>
        protected override void ActivateImpl(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            foreach (ActivityExecutor executor in instance.Executors)
            {
                executor.IsActive = true;
                executor.StartingAt = DateTimeUtil.Now();
                if (!isInstantiating)
                {
                    // 发通知
                }
            }

            // 激活节点实例
            instance.OnActive();

            // 找到来源工作项，并设置为非激活
            ActivityExecutor sourceWorkItem = null;
            foreach (ActivityInstance previous in instance.PreviousInstances)
            {
                if (previous.Executors.TryGet(instance.SourceWorkItemId, out ActivityExecutor swi))
                {
                    sourceWorkItem = swi;
                    break;
                }
            }
            if(sourceWorkItem == null)
            {
                throw new ArgumentException("数据异常，缺少来源工作项！");
            }
            sourceWorkItem.IsActive = false;
        }
    }
}
