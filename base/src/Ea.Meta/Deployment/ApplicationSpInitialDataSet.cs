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

using Ea.Data;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用包规格初始数据集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b71b9403-f34e-46c2-a2f1-14544f65deb7")] //03941bb74ef3c246a2f114544f65deb7
    public sealed class ApplicationSpInitialDataSet: SecondaryMetaModel
    {
        ApplicationSpInitialDataTableCollection includes;
        ApplicationSpRelatedDataTableCollection relateds;
        
        /// <summary>
        /// 
        /// </summary>
        public ApplicationSpInitialDataSet()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal ApplicationSpInitialDataSet(ApplicationSpecification parent)
        {
            Parent = parent;
        }

        /// <summary>
        /// 
        /// </summary>
        internal ApplicationSpecification Parent
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Parent;

        /// <summary>
        /// 包含
        /// </summary>
        public ApplicationSpInitialDataTableCollection Includes
        {
            get => includes ??= new ApplicationSpInitialDataTableCollection(this, nameof(Includes));
        }

        /// <summary>
        /// 关联
        /// </summary>
        public ApplicationSpRelatedDataTableCollection Relateds
        {
            get => relateds ??= new ApplicationSpRelatedDataTableCollection();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            Includes.Initialize(runningContext);

            foreach (ApplicationSpInitialDataTable initialDataTable in Includes)
            {
                Relateds.Add(new ApplicationSpRelatedDataTable()
                {
                    Bentity = runningContext.Service<IBentityService>().Get(initialDataTable.EntityName),
                    ExcludeBfieldNames = initialDataTable.ExcludeBfieldNames
                });
            }

            // 反复关联，直到所有关联都已被加入
            while (AddAllRelated(runningContext, Relateds, Includes))
            {
            }

            // 删除初始数据表
            foreach (ApplicationSpInitialDataTable initialDataTable in Includes)
            {
                Relateds.Remove(initialDataTable.EntityName);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="allRelated"></param>
        /// <param name="initials"></param>
        /// <returns></returns>
        private static bool AddAllRelated(IRunningContext runningContext, ApplicationSpRelatedDataTableCollection allRelated, ApplicationSpInitialDataTableCollection initials)
        {
            bool added = false;
            foreach (ApplicationSpRelatedDataTable associated in allRelated.ToList())
            {
                Bentity bizTable = associated.Bentity;

                foreach (Bfield bfield in bizTable.Fields)
                {
                    // 排除字段
                    if (initials.IsExclude(bfield))
                    {
                        continue;
                    }

                    if (bfield is AbstractSiciteBfield siciteBfield)
                    {
                        // 引用单表
                        if (!allRelated.Contains(siciteBfield.EntitySicite.TargetEntityName))
                        {
                            // 加入新表
                            if (AddRelated(runningContext, allRelated, siciteBfield.EntitySicite.TargetEntityName, siciteBfield))
                            {
                                added = true;
                            }
                        }
                    }
                    else if (bfield is IntCiteBfield intCiteBfield)
                    {
                        // 字典
                        if (!allRelated.Contains(intCiteBfield.EntityIntCite.TargetEntityName))
                        {
                            // 加入新表
                            if (AddRelated(runningContext, allRelated, intCiteBfield.EntityIntCite.TargetEntityName, intCiteBfield))
                            {
                                added = true;
                            }
                        }
                    }
                    else if (bfield is AbstractBiciteBfield biciteBfield)
                    {
                        // 引用多表
                        foreach(EntityBiciteItem biciteItem in biciteBfield.EntityBicite.Items)
                        {
                            if (!allRelated.Contains(biciteItem.TargetEntityName))
                            {
                                // 加入新表
                                if (AddRelated(runningContext, allRelated, biciteItem.TargetEntityName, biciteBfield))
                                {
                                    added = true;
                                }
                            }
                        }
                    }
                }
            }
            return added;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="allRelated"></param>
        /// <param name="entityName"></param>
        /// <param name="citeBfield"></param>
        /// <returns></returns>
        private static bool AddRelated(IRunningContext runningContext, ApplicationSpRelatedDataTableCollection allRelated, string entityName, AbstractCiteBfield citeBfield)
        {
            Bentity bentity;
            if (!runningContext.Service<IBentityService>().TryGet(entityName, out bentity) || bentity.IsConstant)
            {
                return false;
            }

            Bentity citeBentity = runningContext.Service<IBentityService>().Get(citeBfield.Parent.EntityName);
            allRelated.Add(new ApplicationSpRelatedDataTable()
            {
                Bentity = bentity,
                ByBfield = citeBfield
            });
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ApplicationSpecification.InitialDataSet));
        }
    }
}
