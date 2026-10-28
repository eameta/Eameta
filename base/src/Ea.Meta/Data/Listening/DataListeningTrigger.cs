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
using System.Reflection;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Triggering;

namespace Ea.Data.Listening
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataListeningTrigger : AbstractDataTrigger
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly DataListening dataListening;
        private readonly JoinEntityFieldBits listenFieldBits;

        /// <summary>
        /// 适用于新增或删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataListening"></param>
        /// <param name="dataStatus"></param>
        public DataListeningTrigger(Comb id, DataListening dataListening, DataStatus dataStatus)
            : base(id, dataListening.EntityName, dataStatus, null, dataListening.Stage)
        {
            this.dataListening = dataListening;
            SourceMetaModel = dataListening;
        }

        /// <summary>
        /// 适用于修改
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataListening"></param>
        /// <param name="listenFieldBits"></param>
        public DataListeningTrigger(Comb id, DataListening dataListening, JoinEntityFieldBits listenFieldBits)
            : base(id, dataListening.EntityName, DataStatus.Existing, listenFieldBits?.Bits, dataListening.Stage)
        {
            this.dataListening = dataListening;
            this.listenFieldBits = listenFieldBits;
            SourceMetaModel = dataListening;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return dataListening.GetDesigningDisplayName(runningContext) ?? base.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            if (!dataListening.Enable)
            {
                // 侦听器已禁用
                if (Logger.IsDebugEnabled)
                {
                    Logger.DebugFormat(dataListening, "侦听器({0})已禁用。", dataListening.ModelComment ?? dataListening.Id.ToString());
                    Logger.StartStop("侦听器({0})已禁用。", dataListening.ModelComment ?? dataListening.Id.ToString());
                }
                return;
            }

            // 根据关系获取来源，并逐一调用侦听器执行
            foreach(Edata source in GetSources(runningContext, data))
            {
                dataListening.Execute(runningContext, source);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private IEnumerable<Edata> GetSources(IRunningContext runningContext, Edata data)
        {
            if (listenFieldBits == null || listenFieldBits.JoinSequence == null || listenFieldBits.JoinSequence.IsEmpty)
            {
                return new Edata[] {data};
            }

            JoinSequence joinSequence = listenFieldBits.JoinSequence.Reverse();
            return joinSequence.Inquiry(runningContext, data, null);
        }
    }
}
