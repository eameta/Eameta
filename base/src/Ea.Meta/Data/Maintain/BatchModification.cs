using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("939c8303-5f54-4ede-b1ce-ac57ddad7b6d")] //03839c93545fde4eb1ceac57ddad7b6d
    public sealed class BatchModification
    {
        private BatchModifyItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        public BatchModifyItemCollection Items
        {
            get => items ??= new BatchModifyItemCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void Apply(IRunningContext runningContext, Edata data)
        {
            foreach(BatchModifyItem item in Items)
            {
                item.Apply(runningContext, data);
            }
        }
    }
}
