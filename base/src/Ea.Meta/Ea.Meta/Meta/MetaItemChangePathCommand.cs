using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class MetaItemChangePathCommand: AbstractMetaCommand
    {
        private readonly string oldPath;
        private readonly string newPath;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="oldPath"></param>
        /// <param name="newPath"></param>
        internal MetaItemChangePathCommand(MetaStoreType storeType, string oldPath, string newPath)
            : base(storeType)
        {
            this.oldPath = oldPath;
            this.newPath = newPath;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            GetMao().ChangePath(oldPath, newPath);
        }
    }
}
