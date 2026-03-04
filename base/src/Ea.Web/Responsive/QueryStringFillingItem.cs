using Ea.Acting;
using Ea.Expressive;
using Ea.Meta;
using Ea.Web.Responsive.RequestParams;
using Ea.Xml;
using Microsoft.AspNetCore.Http;
using System;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
public abstract class QueryStringFillingItem: SecondaryMetaModelWithCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    public string Name
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public QueryStringFilling Parent
    {
        get => (QueryStringFilling)ParentModel;
        set => SetParentMetaModel(value);
    }

    /// <summary>
    /// 先决条件
    /// </summary>
    public Expression Precondition
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="nameValues"></param>
    internal void Execute(IRunningContext runningContext, ExpressionContext expressionContext, NameObjectCollection nameValues)
    {
        ExecuteImpl(runningContext, expressionContext, nameValues);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="nameValues"></param>
    protected abstract void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext, NameObjectCollection nameValues);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(QueryStringFilling.Items), Plain.Serialize(Id));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="responder"></param>
    /// <param name="itemType"></param>
    /// <returns></returns>
    public static bool IsSupport(IRunningContext runningContext, Responder responder, Type itemType)
    {
        Kernel kernel = runningContext.Kernel;
        QueryStringFillingItemFactory factory = QueryStringFillingItemFactoryManager.GetInstance(kernel).Get(itemType);
        foreach (QueryString queryString in responder.Mold.QueryStrings)
        {
            if (factory.IsMatch(runningContext, queryString))
            {
                return true;
            }
        }
        foreach (RequestParameter requestParameter in responder.GetExtension(runningContext).RequestParameters)
        {
            if (factory.IsMatch(runningContext, requestParameter))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="queryString"></param>
    /// <param name="itemType"></param>
    /// <returns></returns>
    public static bool IsSupport(IRunningContext runningContext, QueryString queryString, Type itemType)
    {
        Kernel kernel = runningContext.Kernel;
        QueryStringFillingItemFactory factory = QueryStringFillingItemFactoryManager.GetInstance(kernel).Get(itemType);
        return factory.IsMatch(runningContext, queryString);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="requestParameter"></param>
    /// <param name="itemType"></param>
    /// <returns></returns>
    public static bool IsSupport(IRunningContext runningContext, RequestParameter requestParameter, Type itemType)
    {
        Kernel kernel = runningContext.Kernel;
        QueryStringFillingItemFactory factory = QueryStringFillingItemFactoryManager.GetInstance(kernel).Get(itemType);
        return factory.IsMatch(runningContext, requestParameter);
    }
}
