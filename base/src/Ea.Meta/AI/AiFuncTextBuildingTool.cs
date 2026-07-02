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

using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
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
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("9e51a103-0054-455a-9454-be079418b01f")] //03a1519e54005a459454be079418b01f
public sealed class AiFuncTextBuildingTool: AiFuncTool
{
    private TextBuilding output;

    #region 输出

    /// <summary>
    /// 输出
    /// </summary>
    public TextBuilding Output
    {
        get => output ?? SetOutput(new TextBuilding());
        set => SetOutput(value);
    }

    /// <summary>
    /// 输出
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private TextBuilding SetOutput(TextBuilding value)
    {
        output = value;
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(Output);
        }
        return output;
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="arguments"></param>
    /// <returns></returns>
    protected override Task<string> ExecuteFunction(IRunningContext runningContext, JsonDictionary arguments)
    {
        ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
        Args.SetExpressionContent(runningContext, expressionContext, arguments);
        return Task.FromResult(Output.Build(runningContext, expressionContext));
    }

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        Output.Initialize(runningContext);
    }

    #endregion
}
