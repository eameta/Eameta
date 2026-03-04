using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("00d77403-c323-4f5c-a219-a6e798421521")] //0374d70023c35c4fa219a6e798421521
    public sealed class IslandModifyInstruction
    {
        private int entitySn;
        private PlainDictionary values;

        /// <summary>
        /// 对应实体表编号
        /// </summary>
        public int EntitySn
        {
            get { return entitySn; }
            set { entitySn = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public PlainDictionary Values
        {
            get { return values ??= new PlainDictionary(); }
            set { values = value; }
        }
    }
}
