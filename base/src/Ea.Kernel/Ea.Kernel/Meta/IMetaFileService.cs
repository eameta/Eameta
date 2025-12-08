using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMetaFileService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        MetaFile GetFile(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out MetaFile file);

        /// <summary>
        /// 
        /// </summary>
        ICollection<MetaFile> Files { get; }
    }
}
