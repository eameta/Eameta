using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ea.Data.Triggering;

namespace Ea.Data.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BentityFileModifyingTrigger : AbstractBentityFileTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="specification"></param>
        internal BentityFileModifyingTrigger(BentityFileBentitySpec specification)
            : base(Plain.DeserializeComb("0374e5b413ed9747b139bf72f27a646f"), specification, DataStatus.Existing, DataTriggerStage.Before)
        {
            SourceMetaModel = specification;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            Process(runningContext, data);
        }
    }
}
