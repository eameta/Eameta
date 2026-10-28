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

namespace Ea.Data.Expressive;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(DataKey), Category = FunctionCategory.Data, ArgCount = 3)]
public sealed class GetDataKeyExpression: FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "GetDataKey";

    /// <summary>
    /// 
    /// </summary>
    public GetDataKeyExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sourcePrefix"></param>
    /// <param name="joinPrefix"></param>
    /// <param name="citeName"></param>
    public GetDataKeyExpression(Expression sourcePrefix, Expression joinPrefix, Expression citeName)
        : base(sourcePrefix, joinPrefix, citeName)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression SourcePrefix
    {
        get { return Children[0]; }
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression JoinPrefix
    {
        get => Children[1];
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression CiteName
    {
        get => Children[2];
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
        return new GetDataKeyExpression();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="options"></param>
    protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
    {
        builder.Append(new GetDataKeyExpressionDisplayText(this));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="resultType"></param>
    /// <returns></returns>
    protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
    {
        string sourcePrefix = SourcePrefix.Evaluate<string>(runningContext, expressionContext);
        string joinPrefix = JoinPrefix.Evaluate<string>(runningContext, expressionContext);
        string citeName = CiteName.Evaluate<string>(runningContext, expressionContext);

        Edata source = expressionContext.VariableSources.Get<Edata>(runningContext, sourcePrefix);

        if (!string.IsNullOrEmpty(joinPrefix))
        {
            JoinSequence joinSequence = JoinSequence.Parse(runningContext, source.EntityName, joinPrefix);

            if (string.IsNullOrEmpty(citeName))
            {
                // 引用模型为空时，可以少算一层关联，减少数据查询
                if (joinSequence.Count == 1)
                {
                    return source.GetDataKey(joinSequence.Last.IdCiting);
                }

                JoinSegment last = joinSequence.Last;
                joinSequence = joinSequence.TrimEnd();
                source = joinSequence.InquiryFirst(runningContext, source, null);
                return source != null ? source.GetDataKey(last.IdCiting) : DataKey.Empty;
            }

            source = joinSequence.InquiryFirst(runningContext, source, null);
        }

        if (source == null)
        {
            return DataKey.Empty;
        }

        if (string.IsNullOrEmpty(citeName))
        {
            return source.DataKey;
        }

        if (source.Entity.Sicites.TryGet(citeName, out EntitySicite entitySicite))
        {
            return source.GetDataKey(entitySicite);
        }
        else
        {
            return source.GetDataKey(source.Entity.Bicites[citeName]);
        }
    }
}
