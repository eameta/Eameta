using Ea.Background.Tasking;
using Ea.Data.Command;
using Ea.Data.Island;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("dec07e03-a1a9-475a-a9d4-c04d5b877d5f")] //037ec0dea9a15a47a9d4c04d5b877d5f
    public sealed class BfieldFormulaRecomputeBgTask : EdataBgTask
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
                bentity.CalculateFormulas(runningContext, targetData);
                if (targetData.IsUpdated())
                {
                    DataIslandBatcher.Get(runningContext).Modify(targetDataKey, targetData.Diff());
                    EdataModifyCommand.Execute(runningContext, targetData);
                }
            }
        }
    }
}
