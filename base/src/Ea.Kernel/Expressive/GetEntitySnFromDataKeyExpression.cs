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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive;

/// <summary>
/// 获取数据全键中的表序部分（类型为Int32类型）
/// </summary>
[FunctionExpression(TOKEN, typeof(DateTime), Category = FunctionCategory.DateTime, ArgCount = 1)]
public sealed class GetEntitySnFromDataKeyExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "GetEntitySnFromDataKey";

    /// <summary>
    /// 
    /// </summary>
    public GetEntitySnFromDataKeyExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dataKey"></param>
    public GetEntitySnFromDataKeyExpression(Expression dataKey) : base(dataKey)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression DataKey
    {
        get { return Children[0]; }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override string Token
    {
        get { return TOKEN; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override Expression Create()
    {
        return new GetEntitySnFromDataKeyExpression();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="resultType"></param>s
    /// <returns></returns>
    protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
    {
        DataKey dataKey = DataKey.EvaluateInternal<DataKey>(runningContext, expressionContext);
        return dataKey.EntitySn;
    }
}
