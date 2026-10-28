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
/// AI内置函数工具：详情查询数据
/// </summary>
[GuidAttribute("6c8ba203-3416-4cea-9ad7-ec675a3fb772")] //03a28b6c1634ea4c9ad7ec675a3fb772
public sealed class AiftDetail: AiInbuiltFuncTool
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

        string idString = arguments.GetValue<string>("id");
        Comb id = Comb.Parse(idString);

        Comb operationId = Comb.Empty;
        if (arguments.TryGetValue<string>("operation", out string operationIdString))
        {
            operationId = Comb.Parse(operationIdString);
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
            Edata data = Inquiry.Get(runningContext, entityName, id);

            if (!operation.CheckDataRange(runningContext, Principal.Current, data, true))
            {
                return await Task.FromResult(Resources.TypeRes_Ea_Operational_Operation_UnauthorizedMessage);
            }

            return await Task.FromResult(data.ToKeyValueJson(runningContext.Kernel).ToJsonString());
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
            Id = Id.Xor(Comb.Parse("03a28b9fe464c549a6ae959c25800a36")),
            Type = AiFuncToolArgType.String,
            Description = "表名",
            Required = true,
        });

        Args.Add(new AiFuncToolArg()
        {
            Name = "id",
            Id = Id.Xor(Comb.Parse("03a28b9fc6eb244a9be0bee0bad2805a")),
            Type = AiFuncToolArgType.String,
            Description = "数据主键",
            Required = true,
        });

        Args.Add(new AiFuncToolArg()
        {
            Name = "operation",
            Id = Id.Xor(Comb.Parse("03a28b9faea3e74b96ada9190d23a0c6")),
            Type = AiFuncToolArgType.String,
            Description = "操作，可选，为空则取默认查询操作",
            Required = false,
        });

        Args.InternalInitialize(runningContext);
    }
}
