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
