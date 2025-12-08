using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e8d67403-540f-457f-a2c1-b4cd3b602f91")] //0374d6e80f547f45a2c1b4cd3b602f91
    public sealed class IslandDeleteInstruction
    {
        /// <summary>
        /// 对应实体表编号
        /// </summary>
        public int EntitySn
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DataId
        {
            get;
            set;
        }
    }
}
