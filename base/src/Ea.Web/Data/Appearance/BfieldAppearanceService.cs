using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Meta;

namespace Ea.Web.Data.Appearance
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBfieldAppearanceService), typeof(IBentityService))]
    sealed class BfieldAppearanceService : AbstractPrimaryMetaModelService, IBfieldAppearanceService
    {
        private IList<BfieldAppearance> appearances;
        private Dictionary<string, Dictionary<string, BfieldAppearance>> dictionary;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<BfieldAppearance> Appearances
        {
            get { return appearances; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public BfieldAppearance Get(string entityName, string bfieldName)
        {
            ArgumentValidation.CheckEmpty("entiytName", entityName);
            ArgumentValidation.CheckEmpty("bfieldName", bfieldName);

            return dictionary[entityName][bfieldName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <param name="bfieldAppearance"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, string bfieldName, out BfieldAppearance bfieldAppearance)
        {
            ArgumentValidation.CheckEmpty("entiytName", entityName);
            ArgumentValidation.CheckEmpty("bfieldName", bfieldName);

            Dictionary<string, BfieldAppearance> bfields;
            if (dictionary.TryGetValue(entityName, out bfields))
            {
                return bfields.TryGetValue(bfieldName, out bfieldAppearance);
            }

            bfieldAppearance = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<BfieldAppearance> GetAll(string entityName)
        {
            return dictionary[entityName].Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return appearances;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;

            appearances = new List<BfieldAppearance>();
            dictionary = new Dictionary<string, Dictionary<string, BfieldAppearance>>();
            foreach(MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, BfieldAppearance.META_PATH, MetaSearchDepth.Descendant, true, false))
            {
                BfieldAppearance bfieldAppearance = metaItem.Deserialize<BfieldAppearance>(kernel);
                ((IPrimaryMetaModel)bfieldAppearance).Initialize(runningContext);

                Dictionary<string, BfieldAppearance> bfields;
                if (!dictionary.TryGetValue(bfieldAppearance.EntityName, out bfields))
                {
                    dictionary.Add(bfieldAppearance.EntityName, bfields = new Dictionary<string, BfieldAppearance>());
                }
                bfields.Add(bfieldAppearance.BfieldName, bfieldAppearance);
                appearances.Add(bfieldAppearance);
            }

            appearances = ((List<BfieldAppearance>) appearances).AsReadOnly();
        }
    }
}
