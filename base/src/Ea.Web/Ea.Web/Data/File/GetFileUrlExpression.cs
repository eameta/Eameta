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
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Web, ArgCount = 1)]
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
                    return WebUtil.BuildFullUrl(siteInternetUrl, FileGet.CreateUrl(runningContext, data, false).ToUrl(runningContext));
                }
            }
            else
            {
                Edata data;
                if (Inquiry.TryGet(runningContext, BentitySpec.Get<BentityFileBentitySpec>(runningContext).EntityName, fileId, out data))
                {
                    return FileGet.CreateUrl(runningContext, data, false).ToUrl(runningContext);
                }
            }

            return string.Empty;
        }
    }
}
