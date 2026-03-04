using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Api
{
    /// <summary>
    /// 字符串结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d52e6e03-3997-4761-82ee-c1018e6e37cd")] //036e2ed59739614782eec1018e6e37cd
    public sealed class ApiStringReturn: ApiReturn<string>
    {
    }
}
