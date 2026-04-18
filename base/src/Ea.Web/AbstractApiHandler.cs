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
                apiReturn = ApiReturn.Create<TR, TD>(Process());
                ReturnJson(JsonUtil.Serialize(Kernel, true, apiReturn));
            }
            catch(Exception ex)
            {
                Logger.Error(String.Format("Api error: {0}.", GetType()), ex);
                apiReturn = new TR();
                if (ex is ValidatingException validatingException)
                {
                    apiReturn.ErrMsg = validatingException.Message;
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
                }
                Comb exceptionTypeId;
                if (Kernel.TryGetTypeId(ex.GetType(), out exceptionTypeId))
                {
                    apiReturn.ErrId = exceptionTypeId;
                }
                ReturnJson(JsonUtil.Serialize(Kernel, true, apiReturn));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract TD Process();
    }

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
}
