using Ea.Meta;
using Ea.Operational;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IGroupByService), typeof(IBentityService), typeof(IOperationService))]
    public sealed class GroupByService : AbstractPrimaryMetaModelService, IGroupByService
    {
        private Dictionary<Comb, GroupBy> dictionary;
        private Dictionary<string, List<GroupBy>> entityMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public GroupBy Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<GroupBy> GetAll()
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<GroupBy> GetAll(string entityName)
        {
            List<GroupBy> groupBys;
            if (entityMap.TryGetValue(entityName, out groupBys))
            {
                return groupBys.AsReadOnly();
            }
            return new List<GroupBy>().AsReadOnly();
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
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;

            Kernel kernel = runningContext.Kernel;

            dictionary = new Dictionary<Comb, GroupBy>();
            entityMap = new Dictionary<string, List<GroupBy>>();

            foreach (GroupBy groupBy in MetaUtil.GetAllEvery<GroupBy>(runningContext, GroupBy.META_PATH, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)groupBy).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(groupBy, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(groupBy.Id, groupBy);
                CUtil.EnsureList<string, GroupBy>(entityMap, groupBy.EntityName).Add(groupBy);
            }

            return result;
        }
    }
}