using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ea.Data.Triggering;
using Ea.FileStoring;

namespace Ea.Data.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBentityFileTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="spec"></param>
        /// <param name="dataStatus"></param>
        /// <param name="stage"></param>
        protected AbstractBentityFileTrigger(Comb id, BentityFileBentitySpec spec, DataStatus dataStatus, DataTriggerStage stage)
            : base(id, spec.EntityName, dataStatus, BuildListenFields(spec), stage)
        {
            Spec = spec;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="specification"></param>
        /// <returns></returns>
        private static EntityFieldBits BuildListenFields(BentityFileBentitySpec specification)
        {
            EntityFieldBits bits = new EntityFieldBits(specification.Bentity.Entity);
            bits.Or(specification.IndexBfield.EntityFieldBits);
            bits.Or(specification.HashBfield.EntityFieldBits);
            bits.Or(specification.SizeBfield.EntityFieldBits);
            return bits.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        protected BentityFileBentitySpec Spec
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected void Process(IRunningContext runningContext, Edata data)
        {
            int diskKey = data.GetInt32(Spec.DiskBfield.EntityFieldName);
            FileIndex temporaryFileIndex = new FileIndex(data.GetComb(Spec.IndexBfield.EntityFieldName),
                                                            data.GetString(Spec.HashBfield.EntityFieldName),
                                                            data.GetInt64(Spec.SizeBfield.EntityFieldName),
                                                            data.GetString(Spec.NameBfield.EntityFieldName),
                                                            data.GetString(Spec.ExtensionBfield.EntityFieldName));

            // 保存文件，返回索引
            FileIndex fileIndex = runningContext.Service<IFileDiskService>().Get(diskKey).GetCustom(runningContext).GetStorage(runningContext).Save(runningContext, temporaryFileIndex);

            data[Spec.IndexBfield.EntityFieldName] = fileIndex.Id;
            data[Spec.DiskBfield.EntityFieldName] = diskKey;
            data[Spec.NameBfield.EntityFieldName] = fileIndex.Name;
            data[Spec.ExtensionBfield.EntityFieldName] = fileIndex.Extension;
            data[Spec.HashBfield.EntityFieldName] = fileIndex.Hash;
            data[Spec.SizeBfield.EntityFieldName] = fileIndex.Size;
        }
    }
}
