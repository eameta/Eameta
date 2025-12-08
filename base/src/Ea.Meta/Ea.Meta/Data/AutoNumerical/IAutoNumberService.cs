using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    public interface IAutoNumberService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        AutoNumber Get(string entityName, string bfieldName);
    }
}
