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
using Ea.Authorization.Data;
using Ea.Concurrent;
using Ea.Data;
using Ea.Meta;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IPurviewPointService), typeof(IModuleService))]
    sealed class PurviewPointService : AbstractPrimaryMetaModelService, IPurviewPointService
    {
        private Dictionary<Comb, PurviewPoint> idDict;
        private Dictionary<Comb, Dictionary<Comb, PurviewPoint>> modulePointsDict;
        private Dictionary<Comb, PurviewPoint> moduleRootDict;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PurviewPoint Get(Comb id)
        {
            return idDict[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out PurviewPoint group)
        {
            return idDict.TryGetValue(id, out group);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public ICollection<PurviewPoint> Points
        {
            get { return idDict.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return idDict.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public PurviewPoint GetTreeByModule(Comb moduleId)
        {
            return moduleRootDict[moduleId];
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
            idDict = new Dictionary<Comb, PurviewPoint>();
            modulePointsDict = new Dictionary<Comb, Dictionary<Comb, PurviewPoint>>();
            moduleRootDict = new Dictionary<Comb, PurviewPoint>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, PurviewPoint.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                IPrimaryMetaModel model = metaItem.Deserialize<IPrimaryMetaModel>(kernel);

                PurviewPoint point = model as PurviewPoint;
                if (point == null)
                {
                    continue;
                }

                try
                {
                    model.Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(ex);
                        continue;
                    }
                    throw;
                }

                idDict.Add(point.Id, point);

                Dictionary<Comb, PurviewPoint> points;
                if (!modulePointsDict.TryGetValue(point.Module.Id, out points))
                {
                    modulePointsDict.Add(point.Module.Id, points = new Dictionary<Comb, PurviewPoint>());
                }
                points.Add(point.Id, point);
            }

            foreach (Module module in runningContext.Service<IModuleService>().Modules)
            {
                Dictionary<Comb, PurviewPoint> map;
                if (!modulePointsDict.TryGetValue(module.Id, out map))
                {
                    map = new Dictionary<Comb, PurviewPoint>();
                }
                moduleRootDict.Add(module.Id, BuildTree(module, map));
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="module"></param>
        /// <param name="map"></param>
        /// <returns></returns>
        private static PurviewPoint BuildTree(Module module, Dictionary<Comb, PurviewPoint> map)
        {
            PurviewPoint root = new PurviewPoint(module);
            foreach (PurviewPoint pp in map.Values)
            {
                if (pp.ParentId.IsEmpty || !map.ContainsKey(pp.ParentId))
                {
                    // 无上级或上级不在本模块中
                    root.Children.Add(pp);
                }
                else
                {
                    map[pp.ParentId].Children.Add(pp);
                }
            }
            return root;
        }
    }
}
