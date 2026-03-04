using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Api
{
    /// <summary>
    /// 错误码和错误信息结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c5429b03-b69e-4208-8b12-3eeee26f132d")] //039b42c59eb608428b123eeee26f132d
    public sealed class ApiErrCodeMsgReturn: ApiReturn<CodeMsg>
    {
    }
}
