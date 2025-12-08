using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBfieldIntercomputationService), typeof(IBentityService))]
    sealed class BfieldIntercomputationService : AbstractPrimaryMetaModelService, IBfieldIntercomputationService
    {
        private IList<BfieldIntercomputation> all;
        private Dictionary<string, IDictionary<string, BfieldIntercomputation>> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <param name="bfieldIntercomputation"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool TryGet<T>(string entityName, string bfieldName, out T bfieldIntercomputation)
            where T : BfieldIntercomputation
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(bfieldName), bfieldName);

            BfieldIntercomputation _bfieldIntercomputation;
            if (CUtil.TryGet(dictionary, entityName, bfieldName, out _bfieldIntercomputation))
            {
                bfieldIntercomputation = (T)_bfieldIntercomputation;
                return true;
            }

            bfieldIntercomputation = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="intercomputations"></param>
        /// <returns></returns>
        public bool TryGetAll(string entityName, out ICollection<BfieldIntercomputation> intercomputations)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);

            IDictionary<string, BfieldIntercomputation> fields;
            if (dictionary.TryGetValue(entityName, out fields))
            {
                intercomputations = fields.Values;
                return true;
            }

            intercomputations = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<BfieldIntercomputation> All
        {
            get { return all; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return all;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;
            Kernel kernel = runningContext.Kernel;
            all = new List<BfieldIntercomputation>();
            dictionary = new Dictionary<string, IDictionary<string, BfieldIntercomputation>>();

            foreach (BfieldIntercomputation intercomputation in MetaUtil.GetAllEvery<BfieldIntercomputation>(runningContext, BfieldIntercomputation.META_PATH, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)intercomputation).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(intercomputation, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }

                CUtil.EnsureAdd(dictionary, intercomputation.EntityName, intercomputation.BfieldName, intercomputation);
                all.Add(intercomputation);
            }

            all = ((List<BfieldIntercomputation>)all).AsReadOnly();

            return result;
        }
    }
}
