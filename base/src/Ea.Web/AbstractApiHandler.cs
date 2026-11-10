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

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Ea.Data.Validating;
using Ea.Web.Responsive;
using Ea.Api;
using Ea.Authorization;
using Ea.Net;
using System.Net;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TR">返回对象类型</typeparam>
    /// <typeparam name="TD">返回对象中的数据类型</typeparam>
    [ResponseException(typeof(ApiExceptionResponseHandler))]
    public abstract class AbstractApiHandler<TR, TD>: AbstractHttpHandler where TR: ApiReturn<TD>, new()
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        protected override sealed void ProcessRequest()
        {
            TR apiReturn;
            try
            {
                ApiProcessResult<TD> processResult = ProcessNew();
                if (processResult.Status == HttpStatus.OK)
                {
                    apiReturn = ApiReturn.Create<TR, TD>(processResult.Data);
                    ReturnJson(JsonUtil.Serialize(Kernel, true, apiReturn));
                }
                else
                {
                    HttpStatus httpStatus;
                    (apiReturn, httpStatus) = BuildWhenError(processResult);
                    ReturnJson(httpStatus, JsonUtil.Serialize(Kernel, true, apiReturn));
                }
            }
            catch(Exception ex)
            {
                Logger.Error(String.Format("Api error: {0}.", GetType()), ex);

                HttpStatus httpStatus = HttpStatus.BadRequest;

                apiReturn = new TR();
                if (ValidatingException.TryFind(ex, out ValidatingException validatingException))
                {
                    apiReturn.ErrMsg = validatingException.Message;
                    httpStatus = HttpStatus.UnprocessableEntity;
                }
                else
                {
                    if (Kernel.Properties.ConfigurationSection.Debug)
                    {
                        apiReturn.ErrMsg = EaException.MessageAndStack(ex);
                    }
                    else
                    {
                        apiReturn.ErrMsg = EaException.Brief(ex);
                    }
                    httpStatus = HttpStatus.InternalServerError;
                }

                Comb exceptionTypeId;
                if (Kernel.TryGetTypeId(ex.GetType(), out exceptionTypeId))
                {
                    apiReturn.ErrId = exceptionTypeId;
                }

                ReturnJson(httpStatus, JsonUtil.Serialize(Kernel, true, apiReturn));
            }
        }

        #region 组装异常信息

        /// <summary>
        /// 组装异常信息
        /// </summary>
        /// <param name="processResult"></param>
        /// <returns></returns>
        private (TR, HttpStatus) BuildWhenError(ApiProcessResult<TD> processResult)
        {
            var tr = new TR();

            // 平台异常时，尽量减少依赖Kernel的操作，避免在异常处理过程中再次触发异常
            if (Kernel.Status != KernelStatus.Normal)
            {
                if (Kernel.Properties.ConfigurationSection.Debug)
                {
                    tr.ErrMsg = Kernel.ErrorBrief;
                    tr.ErrDetail = Kernel.ErrorDetail;
                }
                else
                {
                    tr.ErrMsg = "Internal server error.";
                    tr.ErrDetail = null;
                }
                tr.ErrId = Comb.Empty;
                return (tr, HttpStatus.InternalServerError);
            }

            // 没有异常对象时
            if (processResult.Exception == null)
            {
                if (string.IsNullOrEmpty(processResult.Appendix))
                {
                    // 这里需要记一笔日志，说明ProcessNew返回了一个错误状态，但没有提供异常或附加信息
                    tr.ErrMsg = "Unknown error.";
                    tr.ErrDetail = null;
                }
                else
                {
                    tr.ErrMsg = processResult.Appendix;
                    tr.ErrDetail = null;
                }
                tr.ErrId = Comb.Empty;

                return (tr, processResult.Status);
            }

            // 有异常对象时，按照异常类型处理
            Exception ex = processResult.Exception;
            tr.ErrMsg = Kernel.Resource.GetString(ex.GetType()) ?? ex.GetType().Name;
            if (Kernel.Properties.ConfigurationSection.Debug)
            {
                tr.ErrDetail = EaException.MessageAndStack(ex);
            }
            else
            {
                tr.ErrDetail = null;
            }

            if (Kernel.TryGetTypeId(ex.GetType(), out Comb exceptionTypeId))
            {
                tr.ErrId = exceptionTypeId;
            }

            return (tr, processResult.Status);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual TD Process()
        {
            return default(TD);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual ApiProcessResult<TD> ProcessNew()
        {
            return new ApiProcessResult<TD>(HttpStatus.OK, Process(), null, null);
        }
    }

    #region 异常处理

    /// <summary>
    /// 
    /// </summary>
    internal sealed class ApiExceptionResponseHandler : IExceptionResponseHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="response"></param>
        /// <param name="mold"></param>
        /// <param name="ex"></param>
        public void Process(HttpResponse response, ResponderMold mold, Exception ex)
        {
            ApiStringReturn apiReturn = new() { Data = null};
            string body;
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(ApiExceptionResponseHandler)))
            {
                Kernel kernel = runningContext.Kernel;
                if (kernel.Properties.ConfigurationSection.Debug)
                {
                    apiReturn.ErrMsg = EaException.MessageAndStack(ex);
                }
                else
                {
                    apiReturn.ErrMsg = EaException.Brief(ex);
                }
                Comb exceptionTypeId;
                if (kernel.TryGetTypeId(ex.GetType(), out exceptionTypeId))
                {
                    apiReturn.ErrId = exceptionTypeId;
                }
                body = JsonUtil.Serialize(kernel, true, apiReturn).ToString();
            }
            AbstractHttpHandler.Return(response, AbstractHttpHandler.CONTENT_TYPE_JSON, 200, ex.Message, body);
        }
    }

    #endregion
}
