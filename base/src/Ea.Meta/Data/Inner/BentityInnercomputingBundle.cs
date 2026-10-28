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

using Ea.Data.Filling;
using Ea.Data.Graphic;
using Ea.Data.Island;
using Ea.Service;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BentityInnercomputingBundle
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Bentity bentity;
        private readonly IList<IInnercomputing> intercomputings;
        // 字段公式集合
        private readonly IList<BfieldFormulaInnercomputing> formulae;
        // 交互计算
        private readonly IList<InterInnercomputing> interInnercomputings;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="intercomputings"></param>
        internal BentityInnercomputingBundle(IRunningContext runningContext, Bentity bentity, ICollection<IInnercomputing> intercomputings)
        {
            this.bentity = bentity;

            formulae = new List<BfieldFormulaInnercomputing>();
            interInnercomputings = new List<InterInnercomputing>();
            foreach (IInnercomputing intercomputing in intercomputings)
            {
                if (intercomputing is BfieldFormulaInnercomputing formulaIntercomputing)
                {
                    // 公式计算
                    formulae.Add(formulaIntercomputing);
                }
                else if (intercomputing is InterInnercomputing interInnercomputing)
                {
                    // 交互计算
                    interInnercomputings.Add(interInnercomputing);
                }
            }

            // 进行依赖排序
            this.intercomputings = SortByDependents(intercomputings, out bool cyclicDependency).AsReadOnly();
            CyclicDependency = cyclicDependency;
            formulae = SortByDependents(formulae, out _).AsReadOnly();
            interInnercomputings = SortByDependents(interInnercomputings, out _).AsReadOnly();
        }

        #region 根据依赖关系排序

        /// <summary>
        /// 根据依赖关系排序
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="cyclicDependency">循环依赖</param>
        /// <returns></returns>
        private static List<T> SortByDependents<T>(IEnumerable<T> enumerable, out bool cyclicDependency) where T : IInnercomputing
        {
            cyclicDependency = false;

            Graph<string> graph = new Graph<string>();
            Dictionary<string, List<Node<string>>> map = new Dictionary<string, List<Node<string>>>();
            foreach (T item in enumerable)
            {
                Node<string> node = new Node<string>(item.Key, item);
                graph.Nodes.Add(node);
                foreach (string dependentFieldName in item.DependentFields.Bits.GetFieldNames())
                {
                    CUtil.EnsureList<string, Node<string>>(map, dependentFieldName).Add(node);
                }
            }

            foreach (Node<string> node in graph.Nodes)
            {
                foreach (EntityField affectedField in ((T)node.Data).AffectedFields)
                {
                    List<Node<string>> affectedNodes;
                    if (map.TryGetValue(affectedField.Name, out affectedNodes))
                    {
                        foreach (Node<string> affectedNode in affectedNodes)
                        {
                            graph.Arcs.Add(new Arc<string>(node.Key, affectedNode.Key));
                        }
                    }
                }
            }

            List<T> results = new List<T>();
            foreach (Node<string> node in graph.PopNonafferentsUntilNotFound())
            {
                results.Add((T)node.Data);
            }

            // 存在循环引用
            if (graph.Nodes.Count > 0)
            {
                foreach (Node<string> node in graph.Nodes)
                {
                    T innercomputing = (T)node.Data;
                    innercomputing.CyclicDependency = true;
                    results.Add(innercomputing);
                }
                cyclicDependency = true;
            }

            return results;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get { return bentity; }
        }

        /// <summary>
        /// 循环依赖
        /// </summary>
        public bool CyclicDependency
        {
            get;
            private set;
        }

        /// <summary>
        /// 表内计算（包括公式、表交互计算、聚合子表等）
        /// </summary>
        public IList<IInnercomputing> Intercomputings
        {
            get { return intercomputings; }
        }

        /// <summary>
        /// 公式
        /// </summary>
        public IList<BfieldFormulaInnercomputing> Formulae
        {
            get => formulae;
        }

        /// <summary>
        /// 表交互计算
        /// </summary>
        public IList<InterInnercomputing> InterInnercomputings
        {
            get => interInnercomputings;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="islandBatcher"></param>
        /// <param name="start"></param>
        /// <param name="updatedFields"></param>
        /// <param name="isInteractive">是否交互中（编辑中）</param>
        public void Execute(IRunningContext runningContext, DataIslandBatcher islandBatcher, Edata start, EntityFieldBits updatedFields, bool isInteractive)
        {
            Logger.Start($"{nameof(BentityInnercomputingBundle)} execute {start.DataKey}", nameof(BentityInnercomputingBundle));
            try
            {
                foreach (IInnercomputing intercomputing in Intercomputings)
                {
                    // 交互后场景，屏蔽仅用于交互中的运算
                    if (!isInteractive && intercomputing.InteractiveOnly)
                    {
                        continue;
                    }

                    // 新增时无条件运行，因为新增是所有字段值从无到有，所有字段都发生了变化
                    if (updatedFields != null && !start.IsStatusChanged() && !intercomputing.DependentFields.Bits.IsAnyAnd(updatedFields))
                    {
                        continue;
                    }

                    intercomputing.Execute(runningContext, islandBatcher, start, updatedFields);
                }
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void ExecuteFormulae(IRunningContext runningContext, Edata data)
        {
            foreach (BfieldFormulaInnercomputing intercomputing in Formulae)
            {
                intercomputing.ExecuteWithoutIsland(runningContext, data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="fillingSettings"></param>
        public void ExecuteIntercomputions(IRunningContext runningContext, Edata data, FillingSettings fillingSettings)
        {
            foreach (InterInnercomputing intercomputing in InterInnercomputings)
            {
                intercomputing.Execute(runningContext, data, fillingSettings);
            }
        }
    }
}
