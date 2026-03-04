using System.Collections.Generic;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据批量新增命令
    /// </summary>
    internal sealed class MetaItemBatchAddCommand : AbstractMetaCommand
    {
        private readonly List<MetaItem> metaItems;
        private readonly bool ignoreReadonly;

        /// <summary>
        /// 元数据批量新增命令
        /// </summary>
        /// <param name="type"></param>
        /// <param name="enumerable"></param>
        /// <param name="ignoreReadonly"></param>
        public MetaItemBatchAddCommand(MetaStoreType type, IEnumerable<MetaItem> enumerable, bool ignoreReadonly)
            : base(type)
        {
            Debug.AssertIsNotNull(enumerable);

            metaItems = new List<MetaItem>();
            foreach (MetaItem metaItem in enumerable)
            {
                metaItems.Add(metaItem);
            }
            this.ignoreReadonly = ignoreReadonly;
        }

        /// <summary>
        /// 执行
        /// </summary>
        protected override void Execute()
        {
            GetMao().BatchAdd(metaItems, ignoreReadonly);
        }
    }
}