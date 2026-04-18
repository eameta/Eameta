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
using Ea.FileStoring;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.FileStoring;

/// <summary>
/// 获取附件大小
/// </summary>
[FunctionExpression(TOKEN, typeof(long), Category = FunctionCategory.Data, ArgCount = 1)]
public sealed class GetFileSizeExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "GetFileSize";

    /// <summary>
    /// 
    /// </summary>
    public GetFileSizeExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileId"></param>
    public GetFileSizeExpression(Expression fileId) : base(fileId)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression FileId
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
        return new GetFileSizeExpression();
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
        Comb fileId = FileId.Evaluate<Comb>(runningContext, expressionContext);
        if (fileId.IsEmpty)
        {
            return 0L;
        }

        BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
        Edata data;

        // 优先从数据岛获取，可能是尚未保存的临时文件
        IDataIsland dataIsland = runningContext.NullSafeGetDataIsland();
        if (dataIsland != null)
        {
            if (new DataIslandInquiry(dataIsland).TryGet(runningContext, new DataKey(bentitySpec.Bentity.Entity.Sn, fileId), false, out data))
            {
                return data.GetInt64(bentitySpec.SizeBfield.EntityFieldName);
            }
        }

        // 直接从数据库查询
        if (Inquiry.TryGet(runningContext, bentitySpec.EntityName, fileId, out data))
        {
            return data.GetInt64(bentitySpec.SizeBfield.EntityFieldName);
        }

        return 0L;
    }
}
