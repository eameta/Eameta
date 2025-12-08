using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMetaCssItemService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        MetaCssItem Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cssItem"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out MetaCssItem cssItem);

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<MetaCssItem> Items { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controlTypeId"></param>
        /// <returns></returns>
        IList<MetaCssItem> GetAll(Comb controlTypeId);

        /// <summary>
        /// 
        /// </summary>
        string Hash { get; }

        /// <summary>
        /// 是否为空
        /// </summary>
        bool IsEmpty { get; }
    }
}
