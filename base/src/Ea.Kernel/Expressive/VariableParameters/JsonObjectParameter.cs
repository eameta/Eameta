using Ea.Data;
using Ea.Data.Primitive;
using Ea.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive.VariableParameters
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class JsonObjectParameter : AbstractVariableParameter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <param name="displayName"></param>
        public JsonObjectParameter(string localName, string displayName): base(localName, displayName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override Type Type => typeof(JsonObject);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return ObjectType.Default;
        }
    }
}
