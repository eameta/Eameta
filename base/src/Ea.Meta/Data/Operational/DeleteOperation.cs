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
using System.Runtime.InteropServices;
using Ea.Data.Command;
using Ea.Data.Island;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("99d77403-aa7b-4359-a3a4-9af9b23e909c")] //0374d7997baa5943a3a49af9b23e909c
    public class DeleteOperation : MutateOperation
    {
        /// <summary>
        /// 
        /// </summary>
        public DeleteOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public DeleteOperation(Bentity bentity)
            : base(bentity)
        {
        }

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataId"></param>
        public void Execute(IRunningContext runningContext, Comb dataId)
        {
            DataKey dataKey = new DataKey(Bentity.Entity.Sn, dataId);

            runningContext.CreateDataIsland();
            try
            {
                EdataDeleteCommand.Execute(runningContext, dataKey);
            }
            finally
            {
                runningContext.DeleteDataIsland();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            DisplayName.AddCandidate(new ObjectMultilingualText(UsualText.Delete));
        }
    }
}