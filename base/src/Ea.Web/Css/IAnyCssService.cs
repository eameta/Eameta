using Ea.Meta;
using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    public interface IAnyCssService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        AnyCss Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="anyCss"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out AnyCss anyCss);

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<AnyCss> All { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderExtension"></param>
        /// <returns></returns>
        IEnumerable<AnyCss> GetCsses(ResponderExtension responderExtension);
    }
}
