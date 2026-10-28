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
