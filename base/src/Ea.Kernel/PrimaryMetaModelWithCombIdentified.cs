using System;
using System.Collections.Generic;
using Ea.Meta;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class PrimaryMetaModelWithCombIdentified : PrimaryMetaModel, ICombIdentified
    {
        private Comb id;

        /// <summary>
        /// 
        /// </summary>
        public virtual Comb Id
        {
            get { return id; }
            set
            {
                id = value;
                ClearMetaPath();
            }
        }
    }
}