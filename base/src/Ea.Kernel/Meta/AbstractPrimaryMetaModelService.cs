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
