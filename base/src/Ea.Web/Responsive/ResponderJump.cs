using Ea.Data.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;

namespace Ea.Web.Responsive;

/// <summary>
/// 响应跳转
/// </summary>
public abstract class ResponderJump : SecondaryMetaModelWithCombIdentified
{
    private ResponderKey responderKey;
    private QueryStringFilling queryStringFilling;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public ResponderJumps Parent
    {
        get;
        internal set;
    }

    /// <summary>
    /// 
    /// </summary>
    public override IMetaModel ParentModel => Parent;

    /// <summary>
    /// 先决条件
    /// </summary>
    public Expression Precondition
    {
        get;
        set;
    }

    /// <summary>
    /// 目标页面
    /// </summary>
    public ResponderKey ResponderKey
    {
        get => responderKey;
        set
        {
            SetResponderKeyInternal(value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private void SetResponderKeyInternal(ResponderKey value)
    {
        if (queryStringFilling != null)
        {
            queryStringFilling.ResponderKey = value;
        }
        responderKey = value;
    }

    /// <summary>
    /// 
    /// </summary>
    public QueryStringFilling QueryStringFilling
    {
        get => queryStringFilling ?? SetQueryStringFilling(new QueryStringFilling());
        set => SetQueryStringFilling(value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filling"></param>
    /// <returns></returns>
    private QueryStringFilling SetQueryStringFilling(QueryStringFilling filling)
    {
        if (filling != null)
        {
            filling.SetParentMetaModel(this);
            filling.PropertyName = nameof(QueryStringFilling);
            filling.ResponderKey = ResponderKey;
        }
        return queryStringFilling = filling;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    public bool IsMatch(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        if (Expression.IsNullOrEmpty(Precondition))
        {
            return true;
        }

        return Precondition.Evaluate<bool>(runningContext, expressionContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    public UrlBuilder Evaluate(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        if (ResponderKey.IsEmpty)
        {
            return null;
        }

        UrlBuilder urlBuilder = UrlBuilder.Create(runningContext, ResponderKey);
        if (!QueryStringFilling.IsEmpty)
        {
            QueryStringFilling.Execute(runningContext, expressionContext, urlBuilder.Parameters);
        }
        return urlBuilder;
    }

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    internal void InitializeInternal(IRunningContext runningContext)
    {
        Initialize(runningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected virtual void Initialize(IRunningContext runningContext)
    {
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(ResponderJumps.Items), Id);
    }
}
