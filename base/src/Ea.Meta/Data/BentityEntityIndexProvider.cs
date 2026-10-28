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

using Antlr.Runtime.Tree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityEntityIndexProvider : IEntityIndexProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<EntityIndex> GetAll(IRunningContext runningContext)
        {
            List<EntityIndex> indexes = new List<EntityIndex>();
            foreach(Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                if (bentity.Entity.Type != EntityType.Table)
                {
                    continue;
                }

                // 自动编号字段
                foreach (AutoNumberBfield autoNumberBfield in bentity.GetFields<AutoNumberBfield>())
                {
                    if (autoNumberBfield.EntityField.Unique || bentity.Entity.TokenFieldName == autoNumberBfield.EntityFieldName)
                    {
                        // 唯一约束时，已经有索引，不用重复添加
                        // 自动编号同时是标志时，也不用重复添加
                        continue;
                    }

                    EntityIndex entityIndex = new EntityIndex(true)
                    {
                        EntityName = bentity.EntityName
                    };
                    entityIndex.Fields.Add(new EntityIndexField()
                    {
                        FieldName = autoNumberBfield.EntityField.Name
                    });
                    entityIndex.SetSourceKey(MetaUtil.BuildKey(autoNumberBfield));
                    entityIndex.ModelComment = "由自动编号字段自动生成";
                    indexes.Add(entityIndex);

                }
            }
            return indexes;
        }
    }
}
