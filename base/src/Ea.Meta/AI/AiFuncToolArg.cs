// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// 函数THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using Ea.Acting;
using Ea.Data;
using Ea.Data.Source;
using Ea.Expressive;
using Ea.Json;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// AI函数工具参数
/// </summary>
[XmlSerializable]
[GuidAttribute("b655a103-7111-49ec-89ae-53cd2cc708db")] //03a155b61171ec4989ae53cd2cc708db
public sealed class AiFuncToolArg: SecondaryMetaModelWithCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    public override IMetaModel ParentModel => Parent;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public AiFuncTool Parent
    {
        get;
        internal set;
    }

    /// <summary>
    /// 参数名
    /// </summary>
    public string Name
    {
        get;
        set;
    }

    /// <summary>
    /// 类型
    /// </summary>
    public AiFuncToolArgType Type
    {
        get;
        set;
    }

    /// <summary>
    /// 参数说明
    /// </summary>
    public string Description
    {
        get;
        set;
    }

    /// <summary>
    /// 必填字段
    /// </summary>
    [XmlIgnoreValue(true)]
    public bool Required
    {
        get;
        set;
    } = true;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public DataItemResource DataItemResource
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    internal JsonDictionary GetJsonSchema(IRunningContext runningContext)
    {
        JsonDictionary json = new JsonDictionary();
        switch (Type)
        {
            case AiFuncToolArgType.String:
                json.Add("type", "string");
                break;

            case AiFuncToolArgType.Integer:
                json.Add("type", "integer");
                break;

            case AiFuncToolArgType.ArrayString:
                json.Add("type", "array");
                json.Add("items", new JsonDictionary().Add("type", "string"));
                break;

            case AiFuncToolArgType.ArrayInteger:
                json.Add("type", "array");
                json.Add("items", new JsonDictionary().Add("type", "integer"));
                break;
        }
        json.Add("description", Description);
        return json;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="parameters"></param>
    internal void SetExpressionContent(IRunningContext runningContext, ExpressionContext expressionContext, JsonDictionary parameters)
    {
        JsonObject argJson;
        if (!parameters.TryGet<JsonObject>(Name, out argJson))
        {
            if (Required)
            {
                throw new ValidatingException($"函数{Parent.Name}的参数{Name}为必填！");
            }
            return;
        }

        switch (Type)
        {
            case AiFuncToolArgType.String:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, (string)argJson.As<JsonValue>().Value);
                break;

            case AiFuncToolArgType.Integer:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, Convert.ToInt64(argJson.As<JsonValue>().Value));
                break;

            case AiFuncToolArgType.ArrayString:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, argJson.As<JsonArray>().GetValues<string>());
                break;

            case AiFuncToolArgType.ArrayInteger:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, argJson.As<JsonArray>().GetValues<long>());
                break;

            default:
                throw new NotSupportedException($"Type {Type} doesn't be supported!");
        }
    }

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    internal void Initialize(IRunningContext runningContext)
    {
        switch (Type)
        {
            case AiFuncToolArgType.String:
                DataItemResource = DataItemResource.Create<string>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.Integer:
                DataItemResource = DataItemResource.Create<long>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.ArrayString:
                DataItemResource = DataItemResource.Create<string[]>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.ArrayInteger:
                DataItemResource = DataItemResource.Create<long[]>(false, Parent.Id, Name);
                break;

            default:
                throw new NotSupportedException($"Type {Type} doesn't be supported!");
        }

        DataItemResource.AddDisplayName(Description);
    }

    #endregion

    #region 模型相关方法

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(AiFuncTool.Args), Plain.Serialize(Id));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
    {
        return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
    }

    #endregion
}
