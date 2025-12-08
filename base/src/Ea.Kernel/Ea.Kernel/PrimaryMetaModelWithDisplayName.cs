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
    public abstract class PrimaryMetaModelWithDisplayName : PrimaryMetaModel, IMetaModelDisplayName
    {
        private MetaMultilingualText displayName;

        /// <summary>
        /// 
        /// </summary>
        public virtual MetaMultilingualText DisplayName
        {
            get { return displayName ??= new MetaMultilingualText(this); }
        }
    }
}