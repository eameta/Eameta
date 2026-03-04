using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class MetaItemSetCommand: AbstractMetaCommand
    {
        private readonly MetaItem metaItem;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        internal MetaItemSetCommand(MetaItem metaItem): base(metaItem.StoreType)
        {
#if DEBUG
            Debug.AssertIsNotNull(metaItem);
#endif
            this.metaItem = metaItem;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            GetMao().Set(metaItem);
        }
    }
}
