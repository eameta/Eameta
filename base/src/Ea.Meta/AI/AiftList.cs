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
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
using Ea.Operational;
using Ea.Properties;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// AI内置函数工具：列表查询数据
/// </summary>
[GuidAttribute("688ba203-a3c9-47b4-80f5-37746229afb2")] //03a28b68c9a3b44780f537746229afb2
public sealed class AiftList: AiInbuiltFuncTool
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="arguments"></param>
    /// <returns></returns>
    protected override async Task<string> ExecuteFunction(IRunningContext runningContext, JsonObject arguments)
    {
        string entityName = arguments.GetValue<string>("entity");

        Expression condition = null;
        if (arguments.TryGetValue<string>("condition", out string conditionString))
        {
            try
            {
                condition = ExpressionParser.Parse(runningContext.Kernel, conditionString);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"解析condition参数时发生错误：{ex.Message}", ex);
            }
        }

        Comb operationId = Comb.Empty;
        if (arguments.TryGetValue<string>("operation", out string operationIdString))
        {
            Comb.TryParse(operationIdString, out operationId);
        }
        QueryOperation operation;
        if (operationId.IsEmpty)
        {
            operation = BentityOperation.GetDefault<QueryOperation>(runningContext, entityName);
        }
        else
        {
            operation = runningContext.Service<IOperationService>().Get<QueryOperation>(operationId);
        }
        entityName = operation.EntityName;

        if (!operation.Check(runningContext, true))
        {
            return await Task.FromResult(Resources.TypeRes_Ea_Operational_Operation_UnauthorizedMessage);
        }

        try
        {
            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(entityName, false)
                .Add(condition, true)
                .SetMaxResults(999);

            operation.ProcessCriteria(runningContext, Principal.Current, criteria, false);

            if (criteria.IsNothing)
            {
                return await Task.FromResult(new JsonArray().ToJsonString());
            }

            List<Edata> list = criteria.List();
            JsonArray jsonArray = new JsonArray();
            foreach (Edata data in list)
            {
                jsonArray.Add(data.ToKeyValueJson(runningContext.Kernel));
            }

            return await Task.FromResult(jsonArray.ToJsonString());
        }
        catch (Exception ex)
        {
            return await Task.FromResult(ex.Message);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        Args.Add(new AiFuncToolArg()
        {
            Name = "entity",
            Id = Id.Xor(Comb.Parse("03a28ba54579bc4d90b6adf99a758de2")),
            Type = AiFuncToolArgType.String,
            Description = "表名",
            Required = true,
        });

        Args.Add(new AiFuncToolArg()
        {
            Name = "condition",
            Id = Id.Xor(Comb.Parse("03a28ba568bc5346826246f9bc138f31")),
            Type = AiFuncToolArgType.String,
            Description = "查询条件表达式，文本模糊查询带上表的显示字段作为补充条件",
            Required = false,
        });

        Args.Add(new AiFuncToolArg()
        {
            Name = "operation",
            Id = Id.Xor(Comb.Parse("03a28ba58ee4274296ecdfdc781991e5")),
            Type = AiFuncToolArgType.String,
            Description = "QueryOperation查询操作Id，可选，为空则取默认",
            Required = false,
        });

        Args.InternalInitialize(runningContext);
    }
}
