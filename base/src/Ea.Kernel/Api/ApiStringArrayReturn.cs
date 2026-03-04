using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Api
{
    /// <summary>
    /// 字符串数组结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a3a78503-056a-4580-a5e8-60688f2f7423")] //0385a7a36a058045a5e860688f2f7423
    public sealed class ApiStringArrayReturn: ApiReturn<string[]>
    {
    }
}
