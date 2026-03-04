using Ea.Data;
using Ea.Data.Listening;
using Ea.Meta;
using Ea.Operational;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityAppearanceService), typeof(IBentityService), typeof(IOperationService))]
    sealed class BentityAppearanceService : AbstractPrimaryMetaModelService, IBentityAppearanceService
    {
        private Dictionary<string, BentityAppearance> dictionary = new Dictionary<string, BentityAppearance>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public BentityAppearance Get(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary[entityName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="appearance"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out BentityAppearance appearance)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary.TryGetValue(entityName, out appearance);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<BentityAppearance> Appearances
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
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;
            Kernel kernel = runningContext.Kernel;

            dictionary = new Dictionary<string, BentityAppearance>();
            foreach(BentityAppearance bentityApperance in MetaUtil.GetAllEvery<BentityAppearance>(runningContext, BentityAppearance.META_PATH, MetaSearchDepth.Children, false))
            {
                try
                {
                    bentityApperance.InternalInitialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(bentityApperance, "Fail to initialize BentityAppearance.", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(bentityApperance.EntityName, bentityApperance);
            }

            // 
            foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                if (dictionary.ContainsKey(bentity.EntityName))
                {
                    continue;
                }

                BentityAppearance bentityAppearance = new BentityAppearance(bentity);
                bentityAppearance.InternalInitialize(runningContext);
                dictionary.Add(bentity.EntityName, bentityAppearance);
            }

            return result;
        }
    }
}
