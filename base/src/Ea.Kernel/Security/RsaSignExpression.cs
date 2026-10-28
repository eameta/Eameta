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

namespace Ea.Security;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 4)]
public sealed class RsaSignExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "RsaSign";

    /// <summary>
    /// 
    /// </summary>
    public RsaSignExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="hashAlgorithmName">HASH算法名</param>
    /// <param name="padding">填充方式</param>
    /// <param name="privateKey">私钥</param>
    /// <param name="data">数据</param>
    public RsaSignExpression(Expression hashAlgorithmName, Expression padding, Expression privateKey, Expression data) : base(hashAlgorithmName, padding, privateKey, data)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression HashAlgorithmName
    {
        get { return Children[0]; }
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Padding
    {
        get { return Children[1]; }
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression PrivateKey
    {
        get { return Children[2]; }
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Data
    {
        get { return Children[3]; }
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
        return new RsaSignExpression();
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
        string hashAlgorithmName = HashAlgorithmName.EvaluateInternal<string>(runningContext, expressionContext);
        string padding = Padding.EvaluateInternal<string>(runningContext, expressionContext);
        string privateKey = PrivateKey.EvaluateInternal<string>(runningContext, expressionContext);
        byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);
        return RsaCrypt.Sign(RsaCrypt.GetHashAlgorithmName(hashAlgorithmName), RsaCrypt.GetRSASignaturePadding(padding), privateKey, data);
    }
}
