using Ea.Emit;
using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface ICustomFunService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        CustomFun Get(Comb id);

        /// <summary>
        /// 别名
        /// </summary>
        /// <param name="alias"></param>
        /// <returns></returns>
        CustomFun Get(string alias);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<CustomFun> GetAll();
    }
}
