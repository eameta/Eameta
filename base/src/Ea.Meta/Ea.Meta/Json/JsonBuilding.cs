using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Ea.Json
{
    /// <summary>
    /// Json组装
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("90397803-08ad-46d4-a20b-aa1512f23f5d")] //03783990ad08d446a20baa1512f23f5d
    public class JsonBuilding : SecondaryMetaModel
    {
        private JsonBuildingNode rootNode;

        /// <summary>
        /// 
        /// </summary>
        public JsonBuildingNode RootNode
        {
            get => rootNode ?? SetRootNode(new JsonBuildingDictionaryNode());
            set => SetRootNode(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private JsonBuildingNode SetRootNode(JsonBuildingNode value)
        {
            rootNode = value;
            if (rootNode != null)
            {
                rootNode.SetParentMetaModel(this);
            }
            return rootNode;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public JsonObject Build(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return RootNode.BuildInternal(runningContext, expressionContext, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            if (RootNode == null)
            {
                RootNode = new JsonBuildingDictionaryNode();
            }
            RootNode.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(PropertyName);
        }
    }
}
