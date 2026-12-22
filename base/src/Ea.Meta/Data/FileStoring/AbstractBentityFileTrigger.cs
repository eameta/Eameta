// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
            // 修改时 data 里已经是新值，原索引要从数据库中的当前行取（此时尚未写入新值）；新增时没有原索引
            Comb originalIndexId = Comb.Empty;
            if (data.Status == DataStatus.Existing
                && Inquiry.TryGet(runningContext, data.DataKey, out Edata originalData))
            {
                originalIndexId = originalData.GetComb(Spec.IndexBfield.EntitySicite.LocalIdFieldName);
            }

            int diskKey = data.GetInt32(Spec.DiskBfield.EntityFieldName);
            FileIndex temporaryFileIndex = new FileIndex(data.GetComb(Spec.IndexBfield.EntitySicite.LocalIdFieldName),
                                                            data.GetString(Spec.HashBfield.EntityFieldName),
                                                            data.GetInt64(Spec.SizeBfield.EntityFieldName),
                                                            data.GetString(Spec.NameBfield.EntityFieldName),
                                                            data.GetString(Spec.ExtensionBfield.EntityFieldName));

            // 保存文件，返回索引
            FileIndex fileIndex = runningContext.Service<IFileDiskService>().Get(diskKey).GetCustom(runningContext).GetStorage(runningContext).Save(runningContext, temporaryFileIndex);

            data[Spec.IndexBfield.EntitySicite.LocalIdFieldName] = fileIndex.Id;
            data[Spec.DiskBfield.EntityFieldName] = diskKey;
            data[Spec.NameBfield.EntityFieldName] = fileIndex.Name;
            data[Spec.ExtensionBfield.EntityFieldName] = fileIndex.Extension;
            data[Spec.HashBfield.EntityFieldName] = fileIndex.Hash;
            data[Spec.SizeBfield.EntityFieldName] = fileIndex.Size;

            // 维护文件索引引用数：按实际行数 ± 本次增量回写（存量错误值也会被顺带纠正）
            foreach ((Comb indexId, int delta) in FileIndexReferenceCount.GetSynchronizations(data.Status, originalIndexId, fileIndex.Id))
            {
                FileIndexReferenceCount.Synchronize(runningContext, indexId, delta);
            }
        }
    }
}
