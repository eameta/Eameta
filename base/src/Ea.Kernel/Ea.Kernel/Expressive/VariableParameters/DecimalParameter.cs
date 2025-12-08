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
    public sealed class DecimalParameter : AbstractVariableParameter
    {
        readonly DecimalType dataType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <param name="displayName"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        public DecimalParameter(string localName, string displayName, byte precision, byte scale) : base(localName, displayName)
        {
            dataType = new DecimalType(precision, scale);
        }

        /// <summary>
        /// 
        /// </summary>
        public override Type Type => BaseTypeUtil.TypeDecimal;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            // 分析小数位
            return dataType;
        }
    }
}
