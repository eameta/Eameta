using Ea.Api;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 数据岛同步结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("125f7603-c20a-4fcd-a0de-d7e1f8cd4c14")] //03765f120ac2cd4fa0ded7e1f8cd4c14
    public sealed class IslandSyncReturn: ApiReturn<IslandSyncResult>
    {
    }
}
