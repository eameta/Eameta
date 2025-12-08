using System;
using System.Collections;
using System.Collections.Generic;
using Ea.Properties;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IMetaFileService))]
    sealed class MetaFileService : AbstractPrimaryMetaModelService, IMetaFileService
    {
        private Dictionary<Comb, MetaFile> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MetaFile GetFile(Comb id)
        {
            try
            {
                return dictionary[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new MetaFileException(Formatter.String(Resources.Ex_Ea_Meta_MetaFileService_NotFoundById, id), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out MetaFile file)
        {
            return dictionary.TryGetValue(id, out file);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<MetaFile> Files
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            dictionary = new Dictionary<Comb, MetaFile>();
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, MetaFile.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                MetaFile metaFile = metaItem.Deserialize<MetaFile>(kernel);
                dictionary.Add(metaFile.Id, metaFile);
            }
        }
    }
}
