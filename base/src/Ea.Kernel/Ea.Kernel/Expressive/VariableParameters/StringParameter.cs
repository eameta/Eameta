using Ea.Data;
using Ea.Data.Primitive;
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
    public sealed class StringParameter : AbstractVariableParameter
    {
        readonly StringType dataType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <param name="displayName"></param>
        /// <param name="length"></param>
        public StringParameter(string localName, string displayName, int length): base(localName, displayName)
        {
            dataType = new StringType(length);
        }

        /// <summary>
        /// 
        /// </summary>
        public override Type Type => dataType.NetType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return dataType;
        }
    }
}
