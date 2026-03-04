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
    public sealed class BentityFileAddingTrigger : AbstractBentityFileTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="specification"></param>
        internal BentityFileAddingTrigger(BentityFileBentitySpec specification)
            : base(Plain.DeserializeComb("0374e5b378ed504c995c8f0db16306d4"), specification, DataStatus.New, DataTriggerStage.Before)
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
