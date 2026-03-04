using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Listening
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataListeningService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<DataListening> Listenings { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<DataListening> GetListeningsByEntity(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="listening"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out DataListening listening);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        DataListening Get(Comb id);
    }
}
