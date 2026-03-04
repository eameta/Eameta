using Ea.Background.Tasking;
using Ea.Data;
using Ea.Data.Computing.NumericOffset;
using Ea.Json;
using Ea.Web.Background.Tasking;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Computing.NumericOffset
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class NumericOffsetEnsureTargetBgTaskButton: BgTaskButton<NumericOffsetEnsureTargetBgTask>
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override UrlBuilder GetCreateTaskUrlBuilder()
        {
            return UrlBuilder.Create<TaskCreate>(Kernel).Add(TaskCreate.PARAM_ENTITY, EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        [GuidAttribute("1b1f7403-cdfe-4459-b9ea-ecfe72d0526d")] //03741f1bfecd5944b9eaecfe72d0526d
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        internal sealed class TaskCreate : BgTaskCreate
        {
            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_ENTITY = "entity";

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override BgTaskRunInfo Process()
            {
                string entityName = QueryString.Get<string>(PARAM_ENTITY);
                return NumericOffsetEnsureTargetBgTask.Create(RunningContext, 1, entityName).RunInfo;
            }
        }
    }
}
