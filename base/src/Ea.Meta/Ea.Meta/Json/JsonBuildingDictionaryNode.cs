using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("944e7803-8444-4077-a2ef-a7cea75f0ff0")] //03784e9444847740a2efa7cea75f0ff0
    public sealed class JsonBuildingDictionaryNode: JsonBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        public override sealed JsonBuildingNodeType NodeType => JsonBuildingNodeType.Dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetNodeValueDisplayName()
        {
            return "{ ... }";
        }
    }
}
