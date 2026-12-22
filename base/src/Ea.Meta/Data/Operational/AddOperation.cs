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

using Ea.Authorization;
using Ea.Data.Command;
using Ea.Data.Island;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b5d37403-8702-42c1-8096-2222142db804")] //0374d3b50287c14280962222142db804
    public sealed class AddOperation : EditOperation
    {
        /// <summary>
        /// 
        /// </summary>
        public AddOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public AddOperation(Bentity bentity) : base(bentity)
        {
        }

        /// <summary>
        /// 支持批量导入（勾选后才允许为该新增操作配置批量导入模板）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsBatchImportable
        {
            get;
            set;
        }

        /// <summary>
        /// 字段授权的使用场景
        /// </summary>
        protected internal override BfieldRightUsage RightUsage => BfieldRightUsage.Add;

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataId"></param>
        public void Execute(IRunningContext runningContext, Comb dataId)
        {
            DataKey dataKey = new DataKey(Bentity.Entity.Sn, dataId);

            // 输入数据（输入数据岛）
            IDataIsland inputDataIsland = runningContext.GetDataIsland();

            // 创建新数据岛，用于新建并写入数据
            runningContext.CreateDataIsland();
            Bentity.CreateNew(runningContext, dataId, true, inputDataIsland);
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

                    runningContext.Execute(new EdataAddCommand(dataKey));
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
            DisplayName.AddCandidate(new ObjectMultilingualText(UsualText.Add));
        }
    }
}