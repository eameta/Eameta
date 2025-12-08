using Ea.Expressive;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("744f8b03-2ba8-4b13-b383-3b3ba0e9f8c4")] //038b4f74a82b134bb3833b3ba0e9f8c4
public sealed class QueryStringFillingNormalItem: QueryStringFillingItem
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
        object value = Value.Evaluate(runningContext, expressionContext, typeof(object));
        nameValues.Add(Name, value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
    {
        return Value?.GetDisplayPlain(runningContext, Parent.ExpressionResource);
    }
}
