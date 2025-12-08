using System;
using System.Collections.Generic;
using Ea.Meta;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class SecondaryMetaModelWithCombIdentified : SecondaryMetaModel, ICombIdentified
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }
    }
}