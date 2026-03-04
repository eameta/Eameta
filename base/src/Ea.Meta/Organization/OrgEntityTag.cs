using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Organization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class OrgEntityTag : AbstractEntityTag
    {
        /// <summary>
        /// 
        /// </summary>
        public const string NAME = "Org";

        /// <summary>
        /// 
        /// </summary>
        public override string Name
        {
            get { return NAME; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override bool IsMatch(IRunningContext runningContext, Entity entity)
        {
            return entity.HasIdField;
        }
    }
}
