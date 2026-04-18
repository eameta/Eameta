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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Island;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("92056d03-ecfc-4213-a953-6a2cfbb6268c")] //036d0592fcec1342a9536a2cfbb6268c
    sealed class IslandSync: AbstractApiHandler<IslandSyncReturn, IslandSyncResult>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override IslandSyncResult Process()
        {
            IslandInstructions instructions = JsonUtil.Deserialize<IslandInstructions>(Kernel, ReadPostInput());
            IEntityService entityService = Service<IEntityService>();
            Dictionary<int, IslandCreateInstruction> createInstructions = new Dictionary<int, IslandCreateInstruction>();

            using (DataIslandBatcher batcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                // 创建
                foreach (IslandCreateInstruction instruction in instructions.Creates)
                {
                    createInstructions[instruction.EntitySn] = instruction;
                    Entity entity = entityService.Get(instruction.EntitySn);
                    Comb dataId;
                    string dataIdString;
                    if (instruction.Values.TryGet(entity.IdField.Name, out dataIdString))
                    {
                        dataId = Plain.DeserializeComb(dataIdString);
                    }
                    else
                    {
                        dataId = Comb.NewComb();
                    }
                    Edata data = GetBentity(entity.Name).CreateNew(RunningContext, dataId);
                    if (instruction.Values != null)
                    {
                        data.BatchSet(Kernel, instruction.Values);
                    }
                    batcher.Create(data.DataKey, data.Diff());
                }

                // 修改
                foreach (IslandModifyInstruction instruction in instructions.Modifies)
                {
                    Entity entity = entityService.Get(instruction.EntitySn);
                    Comb dataId = Plain.DeserializeComb((string)instruction.Values[entity.IdField.Name]);
                    batcher.Modify(new DataKey(entity.Sn, dataId), instruction.Values);
                }

                // 删除
                foreach (IslandDeleteInstruction instruction in instructions.Deletes)
                {
                    Comb dataId = instruction.DataId;
                    DataKey dataKey = new DataKey(instruction.EntitySn, dataId);
                    if (batcher.GetInquiry().TryGet(RunningContext, dataKey, true, out Edata data))
                    {
                        batcher.Delete(dataKey, data.ToKeyValuePairs());
                    }
                }

                // 调整顺序
                foreach (IslandReorderInstruction instruction in instructions.Reorders)
                {
                    List<Comb> dataIds = instruction.Ids;
                    // 顺序字段
                    batcher.Reorder(instruction.EntitySn, dataIds);
                }

                batcher.Commit();
            }

            IslandSyncResult result = new IslandSyncResult(RunningContext, (IDataIslandTransaction)RunningContext.GetDataIsland(), instructions.Calcs, createInstructions);
            RunningContext.SaveDataIsland();

            return result;
        }
    }
}
