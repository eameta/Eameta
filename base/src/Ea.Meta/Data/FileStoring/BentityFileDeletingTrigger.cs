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

using Ea.Data.Triggering;
using Ea.FileStoring;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Data.FileStoring
{
    /// <summary>
    /// 表文件删除触发器：解除一处引用，文件索引引用数减一
    /// </summary>
    public sealed class BentityFileDeletingTrigger : AbstractBentityFileTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="specification"></param>
        internal BentityFileDeletingTrigger(BentityFileBentitySpec specification)
            : base(Plain.DeserializeComb("3a9f5c7d2e6148b0a7d3c5e9f1b8426d"), specification, DataStatus.Deleting, DataTriggerStage.Before)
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
            Comb fileIndexId = data.GetComb(Spec.IndexBfield.EntitySicite.LocalIdFieldName);
            if (fileIndexId.IsEmpty)
            {
                // 没有指向文件索引（例如新上传但未落库的行），无需维护
                return;
            }

            FileIndexReferenceCount.Synchronize(runningContext, fileIndexId, -1);
        }
    }
}
