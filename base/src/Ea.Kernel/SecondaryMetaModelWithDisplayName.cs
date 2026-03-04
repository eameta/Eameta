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
    public abstract class SecondaryMetaModelWithDisplayName : SecondaryMetaModel, IMetaModelDisplayName
    {
        private MetaMultilingualText displayName;

        /// <summary>
        /// 
        /// </summary>
        public MetaMultilingualText DisplayName
        {
            get { return displayName ??= CreateDisplayName(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual MetaMultilingualText CreateDisplayName()
        {
            return new MetaMultilingualText(this);
        }
    }
}