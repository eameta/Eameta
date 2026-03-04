using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int64BfieldFormatter: AbstractBfieldFormatter<AbstractInt64Bfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        protected override string Format(IRunningContext runningContext, AbstractInt64Bfield bfield, Edata data)
        {
            long value = data.GetInt64(bfield.EntityFieldName);
            return value.ToString();
        }
    }
}
