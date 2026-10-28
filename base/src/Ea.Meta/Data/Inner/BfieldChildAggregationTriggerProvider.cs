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
using System.Linq;
using System.Reflection;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Triggering;

namespace Ea.Data.Inner;

/// <summary>
/// 
/// </summary>
sealed class BfieldChildAggregationTriggerProvider : AbstractDataTriggerProvider
{
    readonly Comb templateId = Comb.NewComb("03a2875291a2524ba549b86dfdef94e8");

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
    {
        List<IDataTrigger> triggers = new List<IDataTrigger>();

        foreach(Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
        {
            if (bentity.Entity.Type == EntityType.Table && bentity.Entity.HasIdField)
            {
                AddTriggers(runningContext, triggers, bentity);
            }
        }

        foreach (BentityScalar bentityScalar in runningContext.Service<IBentityScalarService>().GetModels(runningContext))
        {
            triggers.Add(new BentityScalarTrigger(bentityScalar, DataStatus.New, DataTriggerStage.After));
            triggers.Add(new BentityScalarTrigger(bentityScalar, DataStatus.Existing, DataTriggerStage.After));
            triggers.Add(new BentityScalarTrigger(bentityScalar, DataStatus.Deleting, DataTriggerStage.After));
        }

        return triggers;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="triggers"></param>
    /// <param name="bentity"></param>
    private void AddTriggers(IRunningContext runningContext, List<IDataTrigger> triggers, Bentity bentity)
    {
        // 相同子表的多个子表规约一起侦听处理
        Dictionary<string, List<BfieldChildAggregation>> child2AggregationMap = new ();

        foreach (Bfield bfield in bentity.Fields)
        {
            if (bfield is AbstractNativeBfield nativeBfield && nativeBfield.ChildAggregation != null && !nativeBfield.ChildAggregation.IsEmpty)
            {
                CUtil.EnsureList(child2AggregationMap, nativeBfield.ChildAggregation.ChildBfieldName).Add(nativeBfield.ChildAggregation);
            }
        }

        if (child2AggregationMap.Count == 0)
        {
            return;
        }

        foreach (KeyValuePair<string, List<BfieldChildAggregation>> keyValue in child2AggregationMap)
        {
            JoinFieldBits joinFieldBits = null;
            foreach(BfieldChildAggregation aggregation in keyValue.Value)
            {
                if (joinFieldBits == null)
                {
                    joinFieldBits = aggregation.GetDependentFields(runningContext);
                }
                else
                {
                    joinFieldBits = joinFieldBits.Merge(aggregation.GetDependentFields(runningContext));
                }
            }

            // 侦听子表的规约字段变化，重算规约
            AbstractChildBfield childBfield = keyValue.Value.First().ChildBfield;
            Bentity childBentity = childBfield.ChildBentity;
            var joinEntityFieldBits = joinFieldBits.GetJoinEntity(childBfield.EntityChild.NegativeJoinSequence.ToString());
            triggers.Add(new BfieldChildAggregationTrigger(templateId, childBentity, childBfield, DataStatus.New, null, DataTriggerStage.After));
            triggers.Add(new BfieldChildAggregationTrigger(templateId, childBentity, childBfield, DataStatus.Existing, joinEntityFieldBits.Bits, DataTriggerStage.After));
            triggers.Add(new BfieldChildAggregationTrigger(templateId, childBentity, childBfield, DataStatus.Deleting, null, DataTriggerStage.After));
        }
    }
}
