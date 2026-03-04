using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Api
{
    /// <summary>
    /// 布尔值结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("75899d03-6cd4-4068-a41c-5c29224a2d03")] //039d8975d46c6840a41c5c29224a2d03
    public sealed class ApiBooleanReturn: ApiReturn<bool>
    {
    }
}
