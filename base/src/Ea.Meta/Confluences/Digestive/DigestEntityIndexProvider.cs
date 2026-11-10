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

using System.Collections.Generic;
using Ea.Data;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 为摘要表声明时间字段索引。
    /// <para>
    /// 摘要片段查询的固定条件是「起始时间 = ? 且结束时间 = ?」（见 ConfluenceMerger），
    /// 没有索引时每次合并都是全表扫描。
    /// </para>
    /// <para>
    /// 由 <c>IEntityIndexService</c> 自动收集，无需手工注册（参照 <c>BentityEntityIndexProvider</c>）。
    /// </para>
    /// </summary>
    internal sealed class DigestEntityIndexProvider : IEntityIndexProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<EntityIndex> GetAll(IRunningContext runningContext)
        {
            List<EntityIndex> indexes = new List<EntityIndex>();

            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                if (bentity.Type != BentityType.Digest)
                {
                    continue;
                }

                AddIndex(indexes, bentity, Confluence.ITEM_OF_STARTING_TIME);
                AddIndex(indexes, bentity, Confluence.ITEM_OF_END_TIME);
                AddIndex(indexes, bentity, Confluence.ITEM_OF_STARTING_TIME, Confluence.ITEM_OF_END_TIME);
            }

            return indexes;
        }

        /// <summary>
        /// 声明一个索引；字段尚未扩展出来时静默跳过。
        /// <para>
        /// <see cref="IEntityIndexProvider.GetAll"/> 可能在 BentityConfigurator 完成字段扩展之前被调用，
        /// 此时摘要的两个时间字段还不存在；抛异常会让整个索引服务启动失败。
        /// </para>
        /// </summary>
        /// <param name="indexes"></param>
        /// <param name="bentity"></param>
        /// <param name="fieldNames"></param>
        private static void AddIndex(List<EntityIndex> indexes, Bentity bentity, params string[] fieldNames)
        {
            foreach (string fieldName in fieldNames)
            {
                if (!bentity.Entity.Fields.Contains(fieldName))
                {
                    return;
                }
            }

            EntityIndex entityIndex = new EntityIndex(true)
            {
                EntityName = bentity.EntityName
            };

            foreach (string fieldName in fieldNames)
            {
                entityIndex.Fields.Add(new EntityIndexField
                {
                    FieldName = fieldName
                });
            }

            entityIndex.SetSourceKey(MetaUtil.BuildKey(bentity));
            entityIndex.ModelComment = "由摘要表自动生成";

            indexes.Add(entityIndex);
        }
    }
}
