using Ea.Background.Tasking;
using Ea.Data.Command;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("acab8303-765e-4404-9643-fdea096e5cbd")] //0383abac5e7604449643fdea096e5cbd
    public sealed class BfieldSameAsRecomputeBgTask : EdataBgTask
    {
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
                Bentity bentity = runningContext.Service<IBentityService>().Get(targetDataKey.EntitySn);
                bentity.CalculateBfieldSameAses(runningContext, targetData);
                if (targetData.IsUpdated())
                {
                    EdataModifyCommand.Execute(runningContext, targetData);
                }
            }
        }
    }
}
