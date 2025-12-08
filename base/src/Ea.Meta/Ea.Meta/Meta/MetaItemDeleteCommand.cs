using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MetaItemDeleteCommand: AbstractMetaCommand
    {
        private readonly string localPath;
        private readonly int lcid;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <param name="lcid"></param>
        public MetaItemDeleteCommand(MetaStoreType storeType, string localPath, int lcid) : base(storeType)
        {
            this.localPath = localPath;
            this.lcid = lcid;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            GetMao().Remove(localPath, lcid);
        }
    }
}
