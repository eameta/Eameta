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
    public sealed class BooleanParameter : AbstractVariableParameter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <param name="displayName"></param>
        public BooleanParameter(string localName, string displayName): base(localName, displayName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override Type Type => BaseTypeUtil.TypeBoolean;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return BooleanType.Default;
        }
    }
}
