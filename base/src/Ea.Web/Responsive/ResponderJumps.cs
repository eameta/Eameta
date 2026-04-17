using Ea.Data.Expressive;
using Ea.Meta;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Responsive;

/// <summary>
/// 响应跳转组
/// </summary>
[XmlSerializable]
[Guid("2cc59f03-b19b-469c-b860-73fb21cccdcf")] //039fc52c9bb19c46b86073fb21cccdcf
public sealed class ResponderJumps : SecondaryMetaModel, IXmlIgnoreDynamic
{
    private ResponderJumpCollection items;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public Control Parent
    {
        get;
        internal set;
    }

    /// <summary>
    /// 
    /// </summary>
    public override IMetaModel ParentModel => Parent;

    /// <summary>
    /// 
    /// </summary>
    public string PropertyName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public ResponderJumpCollection Items
    {
        get => items ??= new ResponderJumpCollection(this);
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public bool IsEmpty
    {
        get { return Items.Count == 0; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    public UrlBuilder Evaluate(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        foreach (ResponderJump jump in Items)
        {
            if (jump.IsMatch(runningContext, expressionContext))
            {
                return jump.Evaluate(runningContext, expressionContext);
            }
        }

        return null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
    {
        return Formatter.String(runningContext.Kernel, UsualTextTemplate.Items, Items.Count);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(PropertyName);
    }

    #region IXmlIgnoreDynamic.IsXmlIgnore

    /// <summary>
    /// 
    /// </summary>
    bool IXmlIgnoreDynamic.IsXmlIgnore
    {
        get => IsEmpty;
    }

    #endregion
}
