using Ea.Authorization;
using Ea.Data;
using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 流程规格，即流程全局配置
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("17989603-c2ab-469b-be04-7ce0944dc882")] //03969817abc29b46be047ce0944dc882
    public sealed class WorkflowSpec: AbstractSingletonMetaModel
    {
        private WorkflowSpecUserCollection users;

        /// <summary>
        /// 
        /// </summary>
        public WorkflowSpecUserCollection Users
        {
            get => users ??= new WorkflowSpecUserCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public JsonDictionary GetJson(IRunningContext runningContext)
        {
            JsonDictionary jsonRoot = new JsonDictionary();
            jsonRoot.Add(nameof(Users), Users.GetJson(runningContext));
            return jsonRoot;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (Users.Count == 0)
            {
                foreach(string entityName in runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(UserEntityTag.NAME))
                {
                    Users.Add(new WorkflowSpecUser() { EntityName = entityName });
                }
            }

            foreach (var user in Users)
            {
                user.Initialize(runningContext);
            }
        }
    }
}
