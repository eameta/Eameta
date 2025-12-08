using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Source;
using Ea.Json;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("64b17d03-1973-4705-b9f4-9290ed347b91")] //037db16473190547b9f49290ed347b91
    public sealed class JsonBuildingNodeDataSources: DataSources
    {
        private JsonBuildingNode jsonBuildingNode;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JsonBuildingNode JsonBuildingNode
        {
            get { return jsonBuildingNode; }
            internal set
            {
                jsonBuildingNode = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override Comb DataResourceOwnerId => JsonBuildingNode?.Id ?? Comb.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(JsonBuildingNode.DataSources));
        }

        /// <summary>
        /// 是否允许多数据源
        /// </summary>
        public override bool EnableMultiple
        {
            get { return true; }
        }
    }
}
