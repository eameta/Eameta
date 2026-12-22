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
using Ea.Authorization;
using Ea.Data.Command;
using Ea.Data.Island;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("93d67403-0205-41da-b0e1-d122951e9596")] //0374d6930502da41b0e1d122951e9596
    public sealed class ModifyOperation : EditOperation
    {
        /// <summary>
        /// 
        /// </summary>
        public ModifyOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public ModifyOperation(Bentity bentity)
            : base(bentity)
        {
        }

        /// <summary>
        /// 字段授权的使用场景
        /// </summary>
        protected internal override BfieldRightUsage RightUsage => BfieldRightUsage.Modify;

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataId"></param>
        public void Execute(IRunningContext runningContext, Comb dataId)
        {
            DataKey dataKey = new DataKey(Bentity.Entity.Sn, dataId);

            IDataIsland inputDataIsland = runningContext.EnsureDataIsland();
            if (runningContext.HasDataIsland())
            {
                inputDataIsland = runningContext.GetDataIsland();
            }
            else
            {
                inputDataIsland = runningContext.CreateDataIsland();
                inputDataIsland.Set(dataKey, Inquiry.Get(runningContext, dataKey).ToKeyValuePairs());
            }

            runningContext.CreateDataIsland();
            try
            {
                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(runningContext, false))
                {
                    // 筛除掉操作和表定义不允许的字段
                    FilterTo(runningContext, inputDataIsland, dataIslandBatcher);

                    Edata data = new DataIslandInquiry(runningContext).Get(runningContext, dataKey);

                    // 编辑后装填
                    if (Postfilling != null && !Postfilling.IsEmpty)
                    {
                        ExpressionContext ec = ExpressionContext.Create(runningContext, Postfilling.ExpressionResource);
                        ec.VariableSources.Set(Postfilling.TargetSourcePrefix, data);
                        Postfilling.Fill(runningContext, ec);
                    }

                    runningContext.Execute(new EdataModifyCommand(data.DataKey));
                }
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
            DisplayName.AddCandidate(new ObjectMultilingualText(UsualText.Modify));
        }
    }
}