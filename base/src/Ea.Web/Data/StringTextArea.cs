using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data;

/// <summary>
/// 文本多行编辑（针对数据上下文中的文本值）
/// </summary>
[XmlSerializable]
[ControlTag(ControlTag.Data)]
[GuidAttribute("d5199e03-ba97-44a9-b75f-602dfd886654")] //039e19d597baa944b75f602dfd886654
public sealed class StringTextArea: HtmlTextArea, IDataControl
{
    /// <summary>
    /// 
    /// </summary>
    [PropertyDesigner(Data1 = typeof(string), DataType2 = typeof(DataItemResource))]
    public string DataName
    {
        get;
        set;
    }

    /// <summary>
    /// 收集数据
    /// </summary>
    /// <param name="prodromal"></param>
    protected override void CollectControl(bool prodromal)
    {
        if (TryGetPostBackValue(out string value))
        {
            DataContext.Set<string>(DataName, value);
        }
        else
        {
            DataContext.Set<string>(DataName, null);
        }
    }
}
