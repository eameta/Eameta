using Ea.Background.Tasking;
using Ea.Data;
using Ea.Data.Computing.Extreme;
using Ea.Json;
using Ea.Web.Background.Tasking;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Computing.Extreme
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExtremumEnsureTargetBgTaskButton: BgTaskButton<ExtremumEnsureTargetBgTask>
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
        [GuidAttribute("0e797e03-9fe5-48d5-b6e3-eee2c4d36502")] //037e790ee59fd548b6e3eee2c4d36502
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
                return ExtremumEnsureTargetBgTask.Create(RunningContext, 1, entityName).RunInfo;
            }
        }
    }
}
