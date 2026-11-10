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
using System.Runtime.InteropServices;
using Ea.Xml;
using Ea.Expressive;
using Ea.Json;

namespace Ea.Web.Api;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[MultipleResponder]
[ResponderExtension(typeof(AnyApiResponderExtension), Category = ResponderCategory.Other)]
[GuidAttribute("bf567803-8738-47e8-b3cf-090689c59f51")] //037856bf3887e847b3cf090689c59f51
public sealed class AnyApi: AbstractHttpHandler
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 
    /// </summary>
    protected override sealed void ProcessRequest()
    {
        try
        {
            Process();
        }
        catch(Exception ex)
        {
            Logger.Error(String.Format("AnyApi error: {0}.", GetType()), ex);
            ApiStringReturn apiReturn = new ApiStringReturn();
            if (ValidatingException.TryFind(ex, out ValidatingException validatingException))
            {
                apiReturn.ErrMsg = validatingException.Message;
            }
            else
            {
                apiReturn.ErrMsg = ex.Message;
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
    private void Process()
    {
        AnyApiResponderExtension extension = Responder.GetExtension<AnyApiResponderExtension>(RunningContext);

        ExpressionContext expressionContext = new ExpressionContext(ExpressionContext, extension.ExpressionResource);
        switch (extension.RequestContentType)
        {
            case Ea.Net.WebRequestContentType.Json:
                expressionContext.Parameters.Set(extension.InputJsonObject.GlobalName, ReadPostJsonInput<JsonNode>());
                break;

            case Ea.Net.WebRequestContentType.Xml:
                expressionContext.Parameters.Set(extension.InputXmlDoc.GlobalName, ReadPostXmlInput());
                break;
        }

        object result = extension.Execute(RunningContext, expressionContext);
        if (result == null)
        {
            return;
        }

        switch (extension.ResponseContentMode)
        {
            case ResponseContentMode.Json:
                ReturnJson((JsonNode)result);
                return;

            case ResponseContentMode.ApiJson:
                ReturnJson(JsonUtil.Serialize(Kernel, true, new ApiRawStringReturn() { Data = ((JsonNode)result).ToJsonString() }));
                return;

            case ResponseContentMode.Xml:
                ReturnXml((string)result);
                return;

            default:
                throw new NotImplementedException();
        }
    }
}
