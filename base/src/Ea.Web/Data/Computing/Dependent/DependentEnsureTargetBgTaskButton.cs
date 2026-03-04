using Ea.Background.Tasking;
using Ea.Data;
using Ea.Data.Computing;
using Ea.Data.Computing.Dependent;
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

namespace Ea.Web.Data.Computing.Dependent
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DependentEnsureTargetBgTaskButton: BgTaskButton<DependentEnsureTargetBgTask>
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
        protected internal override void PreRender()
        {
            base.PreRender();

            DependentTarget target;
            if (!Service<IBentityComputingService>().TryGetTarget<DependentTarget>(EntityName, out target))
            {
                Visible = false;
                return;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [GuidAttribute("6b1f7403-73d6-4c3c-a976-c8004f6d6d53")] //03741f6bd6733c4ca976c8004f6d6d53
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        internal sealed class TaskCreate : BgTaskCreate
        {
            public const string PARAM_ENTITY = "entity";

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override BgTaskRunInfo Process()
            {
                string entityName = QueryString.Get<string>(PARAM_ENTITY);
                return DependentEnsureTargetBgTask.Create(RunningContext, 50, entityName).RunInfo;
            }
        }
    }
}
