using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.Data.Appearance
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBfieldAppearanceService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        ICollection<BfieldAppearance> Appearances { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        BfieldAppearance Get(string entityName, string bfieldName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <param name="bfieldAppearance"></param>
        /// <returns></returns>
        bool TryGet(string entityName, string bfieldName, out BfieldAppearance bfieldAppearance);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<BfieldAppearance> GetAll(string entityName);
    }
}
