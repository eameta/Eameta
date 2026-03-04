using Ea.Expressive;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Responsive;

/// <summary>
/// 请求参数查询条件装填项，在QueryString中声明查询表
/// </summary>
[XmlSerializable]
[GuidAttribute("ae4f8b03-e3d3-4ca2-8d26-985737a977a5")] //038b4faed3e3a24c8d26985737a977a5
public sealed class QueryStringFillingConditionItem: QueryStringFillingItem
{
    /// <summary>
    /// 
    /// </summary>
    public Expression Value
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
    protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext, NameObjectCollection nameValues)
    {
        if (Parent.ResponderKey.IsEmpty)
        {
            return;
        }

        ExpressionResource expressionResource = BuildExpressionResource(runningContext, Parent.ResponderKey, expressionContext.Resource);
        expressionContext = new ExpressionContext(expressionContext, expressionResource);

        Expression value = Value.ToPlain(runningContext, expressionContext);
        nameValues.Add(Name, new ExpressionCompressed(value));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="responderKey"></param>
    /// <param name="expressionResource"></param>
    /// <returns></returns>
    public static ExpressionResource BuildExpressionResource(IRunningContext runningContext, ResponderKey responderKey, ExpressionResource expressionResource)
    {
        Responder responder = Responder.Get(runningContext, responderKey);
        //QueryString queryString = responder.Mold.QueryStrings.InternalGet(Name);
        IEntityResponderExtension responderExtension = (IEntityResponderExtension)responder.GetExtension(runningContext);
        Bentity bentity = runningContext.Service<IBentityService>().Get(responderExtension.EntityName);

        expressionResource = new ExpressionResource(expressionResource);
        VariableExpressionResourceProvider verp = new VariableExpressionResourceProvider(Comb.Empty, string.Empty, bentity, string.Empty);
        expressionResource.Providers.Add(verp);
        expressionResource.Queriables.Set(verp.VariableSourceGlobalName);
        return expressionResource;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
    {
        ExpressionResource expressionResource = BuildExpressionResource(runningContext, Parent.ResponderKey, Parent.ExpressionResource);
        return Value?.GetDisplayPlain(runningContext, expressionResource);
    }

}
