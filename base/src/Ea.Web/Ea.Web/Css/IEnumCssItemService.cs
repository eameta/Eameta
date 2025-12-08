using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    public interface IEnumCssItemService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        ICollection<EnumCssItem> Models { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out EnumCssItem metaModel);
    }
}
