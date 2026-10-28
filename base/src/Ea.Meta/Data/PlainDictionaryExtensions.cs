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

using Ea.Expressive;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data;

/// <summary>
/// 
/// </summary>
public static class PlainDictionaryExtensions
{
    /// <summary>
    /// 为目标表达式上下文分配变量和参数值。
    /// </summary>
    /// <param name="_this"></param>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    public static void AssignTo(this PlainDictionary _this, IRunningContext runningContext, ExpressionContext expressionContext)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);

        ExpressionResource expressionResource = expressionContext.Resource;
        foreach (KeyValuePair<string, object> keyValue in _this)
        {
            if (expressionResource.Variables.TryGet(keyValue.Key, out DataItemResource dir))
            {
                Entity entity = dir.GetSpec<Entity>();
                Comb dataId = (Comb)keyValue.Value;
                Edata data;
                if (dataId.IsEmpty)
                {
                    data = new Edata(entity);
                }
                else
                {
                    data = Inquiry.Get(runningContext, entity.Name, dataId);
                }
                expressionContext.VariableSources.Set(dir.GlobalName, data);
            }
            else
            {
                IParameter parameter = expressionResource.Parameters.Get(runningContext, keyValue.Key);
                expressionContext.Parameters.Set(parameter.Name, keyValue.Value);
            }
        }
    }
}
