using System;
using System.Collections;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractSingletonMetaModelProvider<TM, TS> : AbstractPrimaryMetaModelProvider<TM>
        where TM : class, ISingletonMetaModel, new()
        where TS : ISingletonMetaModelService<TM>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootPath"></param>
        protected AbstractSingletonMetaModelProvider(string rootPath) : base(rootPath, false, MetaSearchDepth.Self, 0)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override sealed bool IsSingleton => true;

        /// <summary>
        /// 
        /// </summary>
        public override sealed Type ServiceType
        {
            get { return typeof (TS); }
        }
    }
}