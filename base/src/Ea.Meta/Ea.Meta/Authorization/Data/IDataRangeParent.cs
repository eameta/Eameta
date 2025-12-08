using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataRangeParent: IMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        Comb Id
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        Module Module { get; }

        /// <summary>
        /// 
        /// </summary>
        Bentity Bentity
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        EitherDataRangeCollection DataRanges
        {
            get;
        }
    }
}
