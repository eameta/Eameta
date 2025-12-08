using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Meta;

namespace Ea.Organization
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IOrgService), typeof(IEntityService))]
    sealed class OrgService: AbstractSingletonMetaModelService<OrgSpecification>, IOrgService
    {
        private IList<string> memberEntityNames;

        /// <summary>
        /// 
        /// </summary>
        public IList<string> MemberEntityNames
        {
            get { return memberEntityNames; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);

            memberEntityNames = runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(OrgEntityTag.NAME).AsReadOnly();
        }
    }
}
