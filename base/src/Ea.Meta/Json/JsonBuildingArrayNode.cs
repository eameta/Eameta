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
    [GuidAttribute("964e7803-1b19-46eb-84e7-737ae0420c57")] //03784e96191beb4684e7737ae0420c57
    public sealed class JsonBuildingArrayNode: JsonBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        public override sealed JsonBuildingNodeType NodeType => JsonBuildingNodeType.Array;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetNodeValueDisplayName()
        {
            return "[ ... ]";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return base.InnerGetDesigningDisplayName(runningContext) + Property;
        }
    }
}
