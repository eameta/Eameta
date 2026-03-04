using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ea.Security;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    [CommandInfection(typeof(IMetaFileService))]
    public sealed class MetaFileDeleteCommand: AbstractCommand
    {
        private readonly Comb id;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public MetaFileDeleteCommand(Comb id)
        {
            this.id = id;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            MetaFile file;
            if (!Service<IMetaFileService>().TryGet(id, out file))
            {
                return;
            }

            MetaItem metaItem = file.CreateCurrentMetaItem(Kernel);

            // 删除内容
            ICollection<MetaItem> contentItems = MetaUtil.GetAll(RunningContext, metaItem.StoreType, metaItem.Path, MetaSearchDepth.Children, true, null, true);
            foreach(MetaItem contentItem in contentItems)
            {
                Execute(MetaUtil.CreateDeleteCommand(RunningContext, contentItem));
            }

            Execute(MetaUtil.CreateDeleteCommand(RunningContext, metaItem));
        }
    }
}
