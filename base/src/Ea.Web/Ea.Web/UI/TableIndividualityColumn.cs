using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("f86d8e03-2f57-41b6-ad80-5c293464b937")] //038e6df8572fb641ad805c293464b937
public sealed class TableIndividualityColumn
{
    /// <summary>
    /// 
    /// </summary>
    public Comb DesignId
    {
        get;
        set;
    }

    /// <summary>
    /// 宽度
    /// </summary>
    public int Width
    {
        get;
        set;
    }
}
