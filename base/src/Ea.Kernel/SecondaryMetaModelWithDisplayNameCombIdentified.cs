using System;
using System.Collections.Generic;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class SecondaryMetaModelWithDisplayNameCombIdentified : SecondaryMetaModelWithDisplayName, ICombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }
    }
}