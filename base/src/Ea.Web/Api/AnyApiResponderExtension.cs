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
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Ea.Acting;
using Ea.Data;
using Ea.Expressive;
using Ea.Expressive.VariableParameters;
using Ea.Globalization;
using Ea.Json;
using Ea.Net;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Api;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("d2567803-e592-4883-a2c9-32f5868efd8c")] //037856d292e58348a2c932f5868efd8c
public sealed class AnyApiResponderExtension : ResponderExtension
{
    private const string NAME_INPUT = "Input";
    private const string NAME_OUTPUT = "Output";

    private ActionSet actionSet;

    private DataItemResource inputJsonObject;
    private DataItemResource inputXmlDoc;

    private DataItemResource outputJsonObject;
    private DataItemResource outputXmlDoc;

    /// <summary>
    /// 请求内容类型
    /// </summary>
    [XmlIgnoreValue(WebRequestContentType.FormUrlEncode)]
    public WebRequestContentType RequestContentType
    {
        get;
        set;
    } = WebRequestContentType.FormUrlEncode;

    /// <summary>
    /// 响应内容模式
    /// </summary>
    [XmlIgnoreValue(ResponseContentMode.Json)]
    public ResponseContentMode ResponseContentMode
    {
        get;
        set;
    } = ResponseContentMode.Json;

    /// <summary>
    /// 
    /// </summary>
    public DataItemResource InputJsonObject
    {
        get => inputJsonObject;
    }

    /// <summary>
    /// 
    /// </summary>
    public DataItemResource InputXmlDoc
    {
        get => inputXmlDoc;
    }

    /// <summary>
    /// 动作集
    /// </summary>
    public ActionSet ActionSet
    {
        get => actionSet ?? SetActionSet(new ActionSet());
        set => SetActionSet(value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private ActionSet SetActionSet(ActionSet value)
    {
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(ActionSet);
        }
        actionSet = value;
        return actionSet;
    }

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        switch (RequestContentType)
        {
            case WebRequestContentType.Json:
                inputJsonObject = DataItemResource.Create(typeof(JsonObject), false, ResponderId, NAME_INPUT, NAME_INPUT)
                    .AddDisplayName(new PlainMultilingualText("输入Json"));
                DataResource.Items.Add(inputJsonObject);
                break;

            case WebRequestContentType.Xml:
                inputXmlDoc = DataItemResource.Create(typeof(XmlDocument), false, ResponderId, NAME_INPUT, NAME_INPUT)
                    .AddDisplayName(new PlainMultilingualText("输入Xml文档"));
                DataResource.Items.Add(inputXmlDoc);
                break;
        }

        switch (ResponseContentMode)
        {
            case ResponseContentMode.Json:
            case ResponseContentMode.ApiJson:
                // 待输出JSON
                outputJsonObject = DataItemResource.Create(typeof(JsonObject), false, ResponderId, NAME_OUTPUT, NAME_OUTPUT)
                    .AddDisplayName(new PlainMultilingualText("待输出Json"));
                DataResource.Items.Add(outputJsonObject);
                break;

            case ResponseContentMode.Xml:
                // 待输出Xml
                outputXmlDoc = DataItemResource.Create(typeof(XmlDocument), false, ResponderId, NAME_OUTPUT, NAME_OUTPUT)
                    .AddDisplayName(new PlainMultilingualText("待输出Xml"));
                DataResource.Items.Add(outputXmlDoc);

                break;

            case ResponseContentMode.Html:
                break;

            case ResponseContentMode.Binary:
                break;
        }

        ActionSet.Initialize(runningContext);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    public object Execute(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        switch (ResponseContentMode)
        {
            case ResponseContentMode.Json:
            case ResponseContentMode.ApiJson:
                expressionContext.Parameters.Set(outputJsonObject.GlobalName, new JsonDictionary());
                break;

            case ResponseContentMode.Xml:
                expressionContext.Parameters.Set(outputXmlDoc.GlobalName, new XmlDocument());
                break;

            case ResponseContentMode.Html:
                throw new NotImplementedException();

            case ResponseContentMode.Binary:
                throw new NotImplementedException();
        }

        ActionSet.Execute(runningContext, expressionContext);
        switch (ResponseContentMode)
        {
            case ResponseContentMode.Json:
            case ResponseContentMode.ApiJson:
                return expressionContext.Parameters.Get(runningContext, outputJsonObject.GlobalName);

            case ResponseContentMode.Xml:
                return expressionContext.Parameters.Get(runningContext, outputXmlDoc.GlobalName);

            case ResponseContentMode.Html:
                throw new NotImplementedException();

            case ResponseContentMode.Binary:
                throw new NotImplementedException();
        }
        throw new NotImplementedException();
    }
}
