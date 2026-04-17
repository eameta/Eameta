using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
[XmlEnumerable(typeof(ResponderJump), true)]
public sealed class ResponderJumpCollection: AbstractCombIdentifiedReorderableSecondaryMetaModelEnumerable<ResponderJump>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="owner"></param>
    internal ResponderJumpCollection(ResponderJumps owner)
    {
        Owner = owner;
    }

    /// <summary>
    /// 
    /// </summary>
    public ResponderJumps Owner
    {
        get;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="controlJump"></param>
    protected override void OnAdded(ResponderJump controlJump)
    {
        base.OnAdded(controlJump);
        controlJump.Parent = Owner;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    public void Initialize(IRunningContext runningContext)
    {
        foreach (ResponderJump controlJump in this)
        {
            controlJump.InitializeInternal(runningContext);
        }
    }
}
