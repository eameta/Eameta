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

using Ea.Data.FileStoring;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 获取附件路径
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Web, ArgCount = 1, ArgOptional = 1)]
    public sealed class GetFileUrlExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetFileUrl";

        /// <summary>
        /// 
        /// </summary>
        public GetFileUrlExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileId"></param>
        public GetFileUrlExpression(Expression fileId) : base(fileId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="isFullPath"></param>
        public GetFileUrlExpression(Expression fileId, Expression isFullPath) : base(fileId, isFullPath)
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
        public Expression IsFullPath
        {
            get { return Children.Count > 1 ? Children[1] : null; }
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
            return new GetFileUrlExpression();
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
                return string.Empty;
            }

            bool isFullPath = false;
            if (IsFullPath != null)
            {
                isFullPath = IsFullPath.Evaluate<bool>(runningContext, expressionContext);
            }

            if (isFullPath)
            {
                string siteInternetUrl = ApplicationCustom.Get(runningContext).InternetUrl;
                if (string.IsNullOrEmpty(siteInternetUrl))
                {
                    return "Please set application's internet url.";
                }

                Edata data;
                if (Inquiry.TryGet(runningContext, BentitySpec.Get<BentityFileBentitySpec>(runningContext).EntityName, fileId, out data))
                {
                    return WebUtil.BuildFullUrl(siteInternetUrl, FileGet.CreateUrl(runningContext, data).ToUrl(runningContext));
                }
            }
            else
            {
                Edata data;
                if (Inquiry.TryGet(runningContext, BentitySpec.Get<BentityFileBentitySpec>(runningContext).EntityName, fileId, out data))
                {
                    return FileGet.CreateUrl(runningContext, data).ToUrl(runningContext);
                }
            }

            return string.Empty;
        }
    }
}
