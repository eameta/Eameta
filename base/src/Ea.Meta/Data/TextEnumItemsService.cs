using Ea.Emit;
using Ea.Meta;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(ITextEnumItemsService))]
    internal sealed class TextEnumItemsService : AbstractPrimaryMetaModelService, ITextEnumItemsService
    {
        private Dictionary<Comb, TextEnumItems> idMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public TextEnumItems Get(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return idMap[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<TextEnumItems> GetAll()
        {
            return idMap.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return idMap.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            idMap = new Dictionary<Comb, TextEnumItems>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, TextEnumItems.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                TextEnumItems tei = metaItem.Deserialize<TextEnumItems>(kernel);
                idMap.Add(tei.Id, tei);
            }
        }
    }
}
