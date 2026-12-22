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
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CiteDependantManager
    {
        private readonly Dictionary<string, BentityDependant> dictionary = new Dictionary<string, BentityDependant>();

        #region 构造函数

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        public CiteDependantManager(BentityConfigurator configurator)
        {
            foreach(Bentity bentity in configurator.Bentities)
            {
                if (bentity.Entity.Type == EntityType.View)
                {
                    // 忽略视图，因为视图只是虚拟表，无实际数据，不需要处理数据关联
                    continue;
                }

                foreach(Bfield bfield in bentity.Fields)
                {
                    AbstractCiteBfield citeBfield = bfield as AbstractCiteBfield;
                    if (citeBfield == null || citeBfield.EntityCite.SkipCitingCheck)
                    {
                        continue;
                    }

                    AbstractSiciteBfield siciteBfield = citeBfield as AbstractSiciteBfield;
                    if (siciteBfield != null)
                    {
                        Add(configurator, new SiciteRequirement(siciteBfield));
                        continue;
                    }

                    AbstractBiciteBfield biciteBfield = citeBfield as AbstractBiciteBfield;
                    if (biciteBfield != null)
                    {
                        foreach(EntityBiciteItem biciteItem in biciteBfield.EntityBicite.Items)
                        {
                            Add(configurator, new BiciteRequirement(biciteBfield, biciteItem.TargetEntityName));
                        }
                        continue;
                    }

                    IntCiteBfield intCiteBfield = citeBfield as IntCiteBfield;
                    if (intCiteBfield != null)
                    {
                        Add(configurator, new IntCiteRequirement(intCiteBfield));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="requirement"></param>
        private void Add(BentityConfigurator configurator, CiteRequirement requirement)
        {
            string require = requirement.Require;
            BentityDependant dependant;
            if (!dictionary.TryGetValue(require, out dependant))
            {
                dictionary.Add(require, dependant = new BentityDependant(configurator.Get(require)));
            }

            dependant.Requirements.InternalAdd(requirement);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public ICollection<BentityDependant> Dependants
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public ICollection<Bfield> GetDependants(string targetEntityName)
        {
            List<Bfield> bfields = new List<Bfield>();
            BentityDependant bentityDependant;
            if (dictionary.TryGetValue(targetEntityName, out bentityDependant))
            {
                foreach(BentityRequirement bentityRequirement in bentityDependant.Requirements)
                {
                    foreach(CiteRequirement citeRequirement in bentityRequirement.Cascading)
                    {
                        bfields.Add(citeRequirement.CiteBfield);
                    }
                    foreach (CiteRequirement citeRequirement in bentityRequirement.Break)
                    {
                        bfields.Add(citeRequirement.CiteBfield);
                    }
                    foreach (CiteRequirement citeRequirement in bentityRequirement.None)
                    {
                        bfields.Add(citeRequirement.CiteBfield);
                    }
                }
            }
            return bfields;
        }

        /// <summary>
        /// 数据删除前调用，检测是否存在数据引用（仅检查删除处理方式为Auto和Check的）
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="data">待删除数据</param>
        internal void OnDeleting(IDao dao, Edata data)
        {
            BentityDependant dependant;
            // 无标识（无主键）表的引用在归类时已按 Cascading 处理（BentityRequirementCollection.GetDeletingMode），
            // 不会出现在 None 中，因此这里只检查有标识表的“检查关系”引用。
            if (!dictionary.TryGetValue(data.EntityName, out dependant) || dependant.Requirements.NoneCount == 0)
            {
                // 无任何引用，不需要处理
                return;
            }

            foreach(BentityRequirement requirement in dependant.Requirements)
            {
                requirement.CheckAll(dao, data);
            }
        }

        #region 监视

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder()
                .AppendFormat("{0} dependants.", dictionary.Count).AppendLine()
                .AppendLine("########################");

            foreach(BentityDependant dependant in dictionary.Values)
            {
                dependant.Inspect(builder);
            }

            return builder.ToString();
        }

        #endregion
    }
}
