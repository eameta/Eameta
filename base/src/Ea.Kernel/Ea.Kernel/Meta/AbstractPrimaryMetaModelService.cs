using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPrimaryMetaModelService : AbstractService, IPrimaryMetaModelService
    {
        private volatile Dictionary<string, IPrimaryMetaModel> pathMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable IPrimaryMetaModelService.GetModels(IRunningContext runningContext)
        {
            return GetModels(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract IEnumerable GetModels(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        bool IPrimaryMetaModelService.TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            return TryGet(runningContext, path, out model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        protected virtual bool TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            return EnsurePathMap(runningContext).TryGetValue(path, out model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Dictionary<string, IPrimaryMetaModel> EnsurePathMap(IRunningContext runningContext)
        {
            if (pathMap == null)
            {
                lock(GetType())
                {
                    if (IsStarted)
                    {
                        pathMap ??= CreatePathMap(runningContext);
                    }
                    else
                    {
                        // 初始化未结束，不缓存结果
                        return CreatePathMap(runningContext);
                    }
                }
            }
            return pathMap;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Dictionary<string, IPrimaryMetaModel> CreatePathMap(IRunningContext runningContext)
        {
            Dictionary<string, IPrimaryMetaModel> map = new Dictionary<string, IPrimaryMetaModel>();
            foreach(IPrimaryMetaModel model in ((IPrimaryMetaModelService)this).GetModels(runningContext))
            {
                map.Add(model.MetaPath, model);
            }
            return map;
        }
    }
}
