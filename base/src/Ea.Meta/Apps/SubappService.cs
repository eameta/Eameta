using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Meta;

namespace Ea.Apps;

/// <summary>
/// 
/// </summary>
[ServiceAttribute(typeof(ISubappService))]
sealed class SubappService : AbstractPrimaryMetaModelService, ISubappService
{
    private Dictionary<Comb, Subapp> idMap;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Subapp Get(Comb id)
    {
        return idMap[id];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="subapp"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out Subapp subapp)
    {
        return idMap.TryGetValue(id, out subapp);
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
    /// <returns></returns>
    protected override string OnStartWithResult(IRunningContext runningContext)
    {
        string result = null;
        Kernel kernel = runningContext.Kernel;
        idMap = new Dictionary<Comb, Subapp>();

        foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, Subapp.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
        {
            Subapp subapp = metaItem.Deserialize<Subapp>(kernel);

            try
            {
                subapp.InternalInitialize(runningContext);
            }
            catch (Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    result = ex.Message;
                    Logger.Error(subapp, $"Fail to initialize {nameof(Subapp)}.", ex);
                    continue;
                }
                throw;
            }

            idMap.Add(subapp.Id, subapp);
        }

        return result;
    }
}
