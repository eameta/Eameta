using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IModuleGroupService))]
    sealed class ModuleGroupService : AbstractPrimaryMetaModelService, IModuleGroupService
    {
        private Dictionary<Comb, ModuleGroup> dictionary;
        private IList<ModuleGroup> sortedGroups;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ModuleGroup Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="moduleGroup"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out ModuleGroup moduleGroup)
        {
            return dictionary.TryGetValue(id, out moduleGroup);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="displayName"></param>
        /// <param name="moduleGroup"></param>
        /// <returns></returns>
        public bool TryFind(IRunningContext runningContext, string displayName, out ModuleGroup moduleGroup)
        {
            foreach (var group in sortedGroups)
            {
                if (group.DisplayName.Get(runningContext) == displayName)
                {
                    moduleGroup = group;
                    return true;
                }
            }

            moduleGroup = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<ModuleGroup> Groups
        {
            get { return sortedGroups; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return sortedGroups;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            dictionary = new Dictionary<Comb, ModuleGroup>();

            foreach (ModuleGroup moduleGroup in MetaUtil.GetAllEvery<ModuleGroup>(runningContext, ModuleGroup.META_PATH_ROOT, MetaSearchDepth.Children, true))
            {
                dictionary.Add(moduleGroup.Id, moduleGroup);
            }

            List<ModuleGroup> sorted = new List<ModuleGroup>(dictionary.Values);
            sorted.Sort();
            sortedGroups = sorted.AsReadOnly();
        }
    }
}
