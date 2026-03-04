using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Meta;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityAppearanceService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        BentityAppearance Get(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="appearance"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out BentityAppearance appearance);

        /// <summary>
        /// 
        /// </summary>
        ICollection<BentityAppearance> Appearances { get; }
    }
}
