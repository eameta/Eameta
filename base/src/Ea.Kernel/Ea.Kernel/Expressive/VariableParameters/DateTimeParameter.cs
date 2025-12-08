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
    public sealed class DateTimeParameter : AbstractVariableParameter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <param name="displayName"></param>
        public DateTimeParameter(string localName, string displayName): base(localName, displayName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override Type Type => BaseTypeUtil.TypeDateTime;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return DateTimeType.Default;
        }
    }
}
