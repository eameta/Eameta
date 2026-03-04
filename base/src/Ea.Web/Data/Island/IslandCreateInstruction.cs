using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("fed67403-a661-4667-86dc-824183a7569d")] //0374d6fe61a6674686dc824183a7569d
    public sealed class IslandCreateInstruction
    {
        private PlainDictionary values;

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
        public PlainDictionary Values
        {
            get { return values ??= new PlainDictionary(); }
            set { values = value; }
        }

        /// <summary>
        /// 删除先决条件（一般是控件上特殊的）
        /// </summary>
        public Expression DeletingPrecondition
        {
            get;
            set;
        }
    }
}
