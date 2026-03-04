using Ea.Data.Expressive;
using Ea.Data.FileStoring;
using Ea.Data.Island;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 变更操作（包括增删改）
    /// </summary>
    public abstract class MutateOperation: BentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        protected MutateOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        protected MutateOperation(Bentity bentity) : base(bentity)
        {
        }
    }
}
