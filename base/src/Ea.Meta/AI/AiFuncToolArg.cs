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
    internal JsonObject GetJsonSchema(IRunningContext runningContext)
    {
        JsonObject json = new JsonObject();
        switch (Type)
        {
            case AiFuncToolArgType.String:
            case AiFuncToolArgType.Int64:
            case AiFuncToolArgType.Decimal:
                json.AddValue("type", "string");
                break;

            case AiFuncToolArgType.Int32:
                json.AddValue("type", "integer");
                break;

            case AiFuncToolArgType.ArrayString:
            case AiFuncToolArgType.ArrayInt64:
            case AiFuncToolArgType.ArrayDecimal:
                json.AddValue("type", "array");
                json.Add("items", new JsonObject().AddValue("type", "string"));
                break;

            case AiFuncToolArgType.ArrayInt32:
                json.AddValue("type", "array");
                json.Add("items", new JsonObject().AddValue("type", "integer"));
                break;
        }
        json.AddValue("description", Description);
        return json;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="parameters"></param>
    internal void SetExpressionContent(IRunningContext runningContext, ExpressionContext expressionContext, JsonObject parameters)
    {
        JsonNode argJson;
        if (!parameters.TryGet<JsonNode>(Name, out argJson))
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
                expressionContext.Parameters.Set(DataItemResource.GlobalName, (string)argJson.AsValue().Value);
                break;

            case AiFuncToolArgType.Int32:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, Convert.ToInt32(argJson.AsValue().Value));
                break;

            case AiFuncToolArgType.Int64:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, Convert.ToInt64(argJson.AsValue().Value));
                break;

            case AiFuncToolArgType.Decimal:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, Convert.ToDecimal(argJson.AsValue().Value));
                break;

            case AiFuncToolArgType.ArrayString:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, argJson.AsArray().GetValues<string>());
                break;

            case AiFuncToolArgType.ArrayInt32:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, argJson.AsArray().GetValues<int>());
                break;

            case AiFuncToolArgType.ArrayInt64:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, argJson.AsArray().GetValues<long>());
                break;

            case AiFuncToolArgType.ArrayDecimal:
                expressionContext.Parameters.Set(DataItemResource.GlobalName, argJson.AsArray().GetValues<decimal>());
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

            case AiFuncToolArgType.Int32:
                DataItemResource = DataItemResource.Create<int>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.Int64:
                DataItemResource = DataItemResource.Create<long>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.Decimal:
                DataItemResource = DataItemResource.Create<decimal>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.ArrayString:
                DataItemResource = DataItemResource.Create<string[]>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.ArrayInt32:
                DataItemResource = DataItemResource.Create<int[]>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.ArrayInt64:
                DataItemResource = DataItemResource.Create<long[]>(false, Parent.Id, Name);
                break;

            case AiFuncToolArgType.ArrayDecimal:
                DataItemResource = DataItemResource.Create<decimal[]>(false, Parent.Id, Name);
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
