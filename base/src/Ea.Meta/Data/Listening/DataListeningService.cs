// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Data.Listening
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IDataListeningService), typeof(IBentityService))]
    internal sealed class DataListeningService : AbstractPrimaryMetaModelService, IDataListeningService
    {
        private readonly ICollection<DataListening> emptyListenings = new List<DataListening>().AsReadOnly();

        private Dictionary<Comb, DataListening> idDictionary;
        private Dictionary<string, IPrimaryMetaModel> pathDictionary;
        private Dictionary<string, List<DataListening>> entityListenings;

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public ICollection<DataListening> Listenings
        {
            get { return idDictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<DataListening> GetListeningsByEntity(string entityName)
        {
            List<DataListening> listenings;
            if (entityListenings.TryGetValue(entityName, out listenings))
            {
                return listenings.AsReadOnly();
            }
            return emptyListenings;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="listening"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out DataListening listening)
        {
            return idDictionary.TryGetValue(id, out listening);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DataListening Get(Comb id)
        {
            return idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return idDictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override bool TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            return pathDictionary.TryGetValue(path, out model);
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;
            Kernel kernel = runningContext.Kernel;
            idDictionary = new Dictionary<Comb, DataListening>();
            pathDictionary = new Dictionary<string, IPrimaryMetaModel>();
            entityListenings = new Dictionary<string, List<DataListening>>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, DataListening.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                DataListening dataListening = metaItem.Deserialize<DataListening>(kernel);
                idDictionary.Add(dataListening.Id, dataListening);
                pathDictionary.Add(dataListening.MetaPath, dataListening);
                try
                {
                    ((IPrimaryMetaModel)dataListening).Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        idDictionary.Remove(dataListening.Id);
                        pathDictionary.Remove(dataListening.MetaPath);
                        Logger.Error(dataListening, "Fail to initialize DataListening.", ex);
                        continue;
                    }
                    throw;
                }

                List<DataListening> listenings;
                if (!entityListenings.TryGetValue(dataListening.EntityName, out listenings))
                {
                    entityListenings.Add(dataListening.EntityName, listenings = new List<DataListening>());
                }
                listenings.Add(dataListening);
            }

            IComparer<DataListening> comparer = DataListening.CreateComparer(runningContext);
            foreach(List<DataListening> list in entityListenings.Values)
            {
                list.Sort(comparer);
            }

            return result;
        }

        #endregion
    }
}