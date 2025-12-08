using Ea.Background.Tasking;
using Ea.Data.Island;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Background.Tasking
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("6d1a7403-0e78-4f79-aee4-595372866948")] //03741a6d780e794faee4595372866948
    [QueryString(PARAM_TASK, typeof(Comb), true)]
    sealed class BgTaskMoveNext : AbstractApiHandler<BgTaskReturn, BgTaskRunInfo>
    {
        public const string PARAM_TASK = "task";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override BgTaskRunInfo Process()
        {
            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, false))
            {
                Comb taskId = QueryString.Get<Comb>(PARAM_TASK);
                BgTask task = BgTaskInquiry.Get(RunningContext, taskId);
                task.MoveNext(RunningContext);
                return task.RunInfo;
            }
        }
    }
}
