using Ea.Data;
using Ea.Data.Inner;
using Ea.Json;
using System.Collections.Generic;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public static class BentityJavascript
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public static JsonDictionary Build(IRunningContext runningContext, Bentity bentity)
        {
            JsonDictionary root = bentity.CreateClientOptions(runningContext.Kernel);

            root.Add("items", bentity.Entity.Fields.Count);

            JsonArray groups = BuildGroups(bentity);
            if (groups.Count > 0)
            {
                root.Add("groups", groups);
            }

            JsonArray listens = BuildListens(runningContext, bentity);
            if (listens.Count > 0)
            {
                root.Add("listens", listens);
            }

            return root;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        /// <returns></returns>
        private static JsonArray BuildGroups(Bentity bentity)
        {
            JsonArray groups = new JsonArray();

            foreach(Bfield bfield in bentity.Fields)
            {
                if (bfield.EntityFields.Count <= 1)
                {
                    continue;
                }

                JsonArray group = new JsonArray();
                foreach(EntityField field in bfield.EntityFields)
                {
                    group.Add(field.Name);
                }
                groups.Add(group);
            }

            return groups;
        }

        /// <summary>
        /// 获取所有需要侦听的字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        private static JsonArray BuildListens(IRunningContext runningContext, Bentity bentity)
        {
            HashSet<string> listens = new HashSet<string>();

            BentityInnercomputingBundle bundle;
            if (runningContext.Service<IInnercomputingService>().TryGet(bentity.EntityName, out bundle))
            {
                foreach (IInnercomputing intercomputation in bundle.Intercomputings)
                {
                    foreach (string fieldName in intercomputation.DependentFields.Bits.GetFieldNames())
                    {
                        listens.Add(fieldName);
                    }
                }
            }

            return new JsonArray().AddRange(listens);
        }
    }
}
