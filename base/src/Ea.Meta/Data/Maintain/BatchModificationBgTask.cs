using Ea.Background.Tasking;
using Ea.Data.Command;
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
    [GuidAttribute("b9a98303-f09b-45a1-b830-a6bd0cdf944d")] //0383a9b99bf0a145b830a6bd0cdf944d
    public sealed class BatchModificationBgTask : EdataBgTask
    {
        /// <summary>
        /// 
        /// </summary>
        public BatchModification Modification
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BgTaskItem taskItem)
        {
            foreach (string targetDataKeyString in taskItem.Content.Split(Formatter.COMMA_CHAR))
            {
                DataKey targetDataKey = Plain.DeserializeDataKey(targetDataKeyString);
                Edata targetData = Inquiry.Get(runningContext, targetDataKey);
                Modification.Apply(runningContext, targetData);
                if (targetData.IsUpdated())
                {
                    EdataModifyCommand.Execute(runningContext, targetData);
                }
            }
        }
    }
}
