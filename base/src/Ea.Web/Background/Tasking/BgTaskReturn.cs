using Ea.Api;
using Ea.Background.Tasking;
using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Background.Tasking
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("561a7403-244a-4221-9cfd-c2b5ae4bde56")] //03741a564a2421429cfdc2b5ae4bde56
    public sealed class BgTaskReturn: ApiReturn<BgTaskRunInfo>
    {
    }
}
