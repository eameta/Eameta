using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Security, ArgCount = 2)]
public class DigitalIdentityCredentialIsValidExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "DigitalIdentityCredentialIsValid";

    /// <summary>
    /// 
    /// </summary>
    public DigitalIdentityCredentialIsValidExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="credential"></param>
    /// <param name="licensee"></param>
    public DigitalIdentityCredentialIsValidExpression(Expression credential, Expression licensee) : base(credential, licensee)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Credential
    {
        get { return Children[0]; }
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Licensee
    {
        get { return Children[1]; }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override string Token
    {
        get { return TOKEN; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override Expression Create()
    {
        return new DigitalIdentityCredentialIsValidExpression();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="resultType"></param>
    /// <returns></returns>
    protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
    {
        string credential = Credential.EvaluateInternal<string>(runningContext, expressionContext);
        string licensee = Licensee.EvaluateInternal<string>(runningContext, expressionContext);

        try
        {
            DigitalIdentityCredentialSlim dicSlim = DigitalIdentityCredentialSlim.CreateSlim(credential);
            return dicSlim.Verified && dicSlim.Licensee == licensee;
        }
        catch
        {
            try
            {
                DigitalIdentityCredential dic = DigitalIdentityCredential.Create(credential);
                return dic.Verified && dic.Licensee == licensee;
            }
            catch
            {
                return false;
            }
        }
    }
}
