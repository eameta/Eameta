using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMenuService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        ICollection<MenuTree> Trees { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        MenuTree Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="menuTree"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out MenuTree menuTree);
    }
}
