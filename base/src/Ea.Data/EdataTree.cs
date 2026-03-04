using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public class EdataTree : Tree<Edata>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public EdataTree(Edata value) : base(value)
        {
        }
    }
}
