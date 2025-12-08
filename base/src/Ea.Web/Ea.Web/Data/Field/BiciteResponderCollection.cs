using Ea.Xml;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Web.Data.Field;

/// <summary>
/// 
/// </summary>
[XmlEnumerable(typeof(BiciteResponder))]
public sealed class BiciteResponderCollection : IEnumerable<BiciteResponder>, IXmlEnumerable
{
    readonly Dictionary<string, BiciteResponder> dictionary = new Dictionary<string, BiciteResponder>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="biciteReponder"></param>
    public void Add(BiciteResponder biciteReponder)
    {
        ArgumentValidation.CheckNull(nameof(biciteReponder), biciteReponder);
        ArgumentValidation.CheckEmpty($"{nameof(biciteReponder)}.{nameof(BiciteResponder.EntityName)}", biciteReponder.EntityName);
        dictionary[biciteReponder.EntityName] = biciteReponder;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    void IXmlEnumerable.Add(object item)
    {
        Add((BiciteResponder)item);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="entityName"></param>
    /// <param name="biciteReponder"></param>
    /// <returns></returns>
    public bool TryGet(string entityName, out BiciteResponder biciteReponder)
    {
        ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
        return dictionary.TryGetValue(entityName, out biciteReponder);
    }

    /// <summary>
    /// 
    /// </summary>
    public int Count
    {
        get => dictionary.Count;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<BiciteResponder> IEnumerable<BiciteResponder>.GetEnumerator()
    {
        return dictionary.Values.GetEnumerator();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return dictionary.Values.GetEnumerator();
    }
}
