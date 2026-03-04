using Ea.Expressive;
using Ea.Json;
using Ea.Xml;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Ea.Acting;

namespace Ea.Json
{
    /// <summary>
    /// 组装Json动作
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e6627803-619f-4427-8c85-b2ddf4a26392")] //037862e69f6127448c85b2ddf4a26392
    public sealed class JsonBuildingAction: Action
    {
        private JsonBuilding jsonBuilding;

        /// <summary>
        /// 
        /// </summary>
        public JsonBuilding JsonBuilding
        {
            get => jsonBuilding ?? SetJsonBuilding(new JsonBuilding());
            set => SetJsonBuilding(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private JsonBuilding SetJsonBuilding(JsonBuilding value)
        {
            jsonBuilding = value;
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(JsonBuilding);
            }
            return jsonBuilding;
        }

        /// <summary>
        /// 目标对象参数名
        /// </summary>
        public string TargetName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);
            JsonBuilding.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            JsonObject json = JsonBuilding.Build(runningContext, expressionContext);
            expressionContext.Parameters.Replace(TargetName, json);
        }
    }
}
