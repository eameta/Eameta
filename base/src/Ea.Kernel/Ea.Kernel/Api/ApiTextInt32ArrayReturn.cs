using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Api
{
    /// <summary>
    /// 文字值数组结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("45667e03-1f20-44dd-a85a-f64f933421b1")] //037e6645201fdd44a85af64f933421b1
    public sealed class ApiTextInt32ArrayReturn : ApiReturn<TextInt32[]>
    {
    }
}
