using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Field;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("5f339403-fbad-4b24-93ec-6a6a502afb54")] //0394335fadfb244b93ec6a6a502afb54
public sealed class BiciteResponder
{
    /// <summary>
    /// 
    /// </summary>
    public string EntityName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public ResponderKey ResponderKey
    {
        get;
        set;
    }
}
