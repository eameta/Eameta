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
using System.Linq;
using System.Text;
using Ea.Data.Computing.Dependent;
using Ea.Extensive;
using Ea.Meta;
using Ea.Properties;

namespace Ea.Data.Computing
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityComputingService), typeof(IBentityService))]
    sealed class BentityComputingService : AbstractPrimaryMetaModelService, IBentityComputingService
    {
        private static readonly ICollection<BentityComputingTarget> emptyBentityComputingTarget = new List<BentityComputingTarget>().AsReadOnly();

        private readonly IList<BentityComputing> empties = new List<BentityComputing>().AsReadOnly();

        private Dictionary<Comb, BentityComputing> dictionary;
        private Dictionary<string, List<BentityComputing>> entityComputings;

        private IDictionary<string, IDictionary<Type, BentityComputingTarget>> targetMap;

        /// <summary>
        /// 获取全部表间联动模型
        /// </summary>
        ICollection<BentityComputing> IBentityComputingService.All
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IEnumerable<T> IBentityComputingService.GetAll<T>()
        {
            foreach(BentityComputing computing in dictionary.Values)
            {
                if (computing is T bc)
                {
                    yield return bc;
                }
            }
        }

        /// <summary>
        /// 获取指定实体的全部表间联动模型
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<BentityComputing> GetAllByEntity(string entityName)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            List<BentityComputing> computings;
            if (entityComputings.TryGetValue(entityName, out computings))
            {
                return computings.AsReadOnly();
            }
            return empties;
        }

        /// <summary>
        /// 获取指定实体的全部表间联动模型
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public IEnumerable<T> GetAllByEntity<T>(string entityName) where T: BentityComputing
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            List<BentityComputing> computings;
            if (entityComputings.TryGetValue(entityName, out computings))
            {
                foreach(BentityComputing computing in computings)
                {
                    if (computing is T target)
                    {
                        yield return target;
                    }
                }
            }
        }

        /// <summary>
        /// 尝试获取指定标识的表间联动模型
        /// </summary>
        /// <param name="id"></param>
        /// <param name="computing"></param>
        /// <returns></returns>
        bool IBentityComputingService.TryGet(Comb id, out BentityComputing computing)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return dictionary.TryGetValue(id, out computing);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="entityName"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool TryGetTarget<T>(string entityName, out T target) where T: BentityComputingTarget
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);

            IDictionary<Type, BentityComputingTarget> typeTargets;
            if (targetMap.TryGetValue(entityName, out typeTargets))
            {
                BentityComputingTarget bentityComputingTarget;
                if (typeTargets.TryGetValue(typeof(T), out bentityComputingTarget))
                {
                    target = (T)bentityComputingTarget;
                    return true;
                }
            }

            target = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<BentityComputingTarget> GetTarges(string entityName)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);

            IDictionary<Type, BentityComputingTarget> typeTargets;
            if (targetMap.TryGetValue(entityName, out typeTargets))
            {
                return typeTargets.Values;
            }
            return emptyBentityComputingTarget;
        }

        /// <summary>
        /// 获取指定标识的表间联动模型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public BentityComputing Get(Comb id)
        {
            return dictionary[id];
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
            dictionary = new Dictionary<Comb, BentityComputing>();
            entityComputings = new Dictionary<string, List<BentityComputing>>();

            foreach (BentityComputing computing in MetaUtil.GetAllEvery<BentityComputing>(runningContext, BentityComputing.META_PATH, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)computing).Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(computing, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(computing.Id, computing);
                CUtil.EnsureList<string, BentityComputing>(entityComputings, computing.SourceEntityName).Add(computing);
            }

            try
            {
                ValidateDependentCycles(dictionary.Values.OfType<DependentComputing>());
            }
            catch (Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    result = ex.Message;
                    Logger.Error(ex);
                }
                else
                {
                    throw;
                }
            }

            foreach (List<BentityComputing> list in entityComputings.Values)
            {
                list.Sort(BentityComputing.CreateComparer(runningContext));
            }

            // 目标模型
            // 获取所有目标模型生成器
            Dictionary<Type, BentityComputingTargetBuilder> builders = new Dictionary<Type, BentityComputingTargetBuilder>();
            foreach(BentityComputingTargetBuilder builder in runningContext.Kernel.Extension.CreateInstances<BentityComputingTargetBuilder>())
            {
                builders.Add(builder.ComputingType, builder);
            }
            // 将联动模型加入到对应的目标模型中
            foreach(BentityComputing computing in dictionary.Values)
            {
                BentityComputingTargetBuilder builder;
                if (builders.TryGetValue(computing.GetType(), out builder))
                {
                    builder.AddComputing(runningContext, computing);
                }
            }

            // 生成目标模型，并加入服务中
            targetMap = new Dictionary<string, IDictionary<Type, BentityComputingTarget>>();
            foreach(BentityComputingTargetBuilder builder in builders.Values)
            {
                foreach(BentityComputingTarget target in builder.Build(runningContext))
                {
                    target.InitializeInternel(runningContext);
                    CUtil.EnsureAdd<string, Type, BentityComputingTarget>(targetMap, target.TargetEntityName, builder.TargetType, target);
                }
            }

            return result;
        }

        /// <summary>
        /// 校验依存联动模型的来源表→目标表关系是否存在循环依赖（含同表自联动）
        /// </summary>
        /// <param name="computings"></param>
        internal static void ValidateDependentCycles(IEnumerable<DependentComputing> computings)
        {
            ArgumentValidation.CheckNull(nameof(computings), computings);

            Dictionary<string, List<DependentComputing>> edges = new Dictionary<string, List<DependentComputing>>(StringComparer.OrdinalIgnoreCase);
            foreach (DependentComputing computing in computings)
            {
                if (computing == null || String.IsNullOrEmpty(computing.SourceEntityName) || String.IsNullOrEmpty(computing.TargetEntityName))
                {
                    continue;
                }
                if (String.Equals(computing.SourceEntityName, computing.TargetEntityName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_BentityComputingService_DependentCycle, computing.SourceEntityName));
                }
                List<DependentComputing> list;
                if (!edges.TryGetValue(computing.SourceEntityName, out list))
                {
                    list = new List<DependentComputing>();
                    edges.Add(computing.SourceEntityName, list);
                }
                list.Add(computing);
            }

            HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> visiting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> path = new List<string>();
            foreach (string entityName in edges.Keys)
            {
                if (!visited.Contains(entityName))
                {
                    VisitDependentEntity(entityName, edges, visiting, visited, path);
                }
            }
        }

        /// <summary>
        /// 深度优先遍历依存联动实体图，发现回路时抛出异常
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="edges"></param>
        /// <param name="visiting"></param>
        /// <param name="visited"></param>
        /// <param name="path"></param>
        private static void VisitDependentEntity(string entityName, Dictionary<string, List<DependentComputing>> edges, HashSet<string> visiting, HashSet<string> visited, List<string> path)
        {
            visiting.Add(entityName);
            path.Add(entityName);
            List<DependentComputing> list;
            if (edges.TryGetValue(entityName, out list))
            {
                foreach (DependentComputing computing in list)
                {
                    string targetEntityName = computing.TargetEntityName;
                    if (visiting.Contains(targetEntityName))
                    {
                        int index = path.FindIndex(item => String.Equals(item, targetEntityName, StringComparison.OrdinalIgnoreCase));
                        List<string> cycle = path.GetRange(index, path.Count - index);
                        cycle.Add(targetEntityName);
                        throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_BentityComputingService_DependentCycle, String.Join(" → ", cycle)));
                    }
                    if (!visited.Contains(targetEntityName))
                    {
                        VisitDependentEntity(targetEntityName, edges, visiting, visited, path);
                    }
                }
            }
            path.RemoveAt(path.Count - 1);
            visiting.Remove(entityName);
            visited.Add(entityName);
        }
    }
}
