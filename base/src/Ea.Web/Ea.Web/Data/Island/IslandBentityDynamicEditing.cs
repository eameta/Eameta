using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 动态可编辑性
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b0627603-9670-4546-98a3-86e0e9ba24a7")] //037662b07096464598a386e0e9ba24a7
    public class IslandBentityDynamicEditing
    {
        /// <summary>
        /// 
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

        /// <summary>
        /// 
        /// </summary>
        public JsonDictionary Items
        {
            get;
            set;
        } = new JsonDictionary();
    }
}
