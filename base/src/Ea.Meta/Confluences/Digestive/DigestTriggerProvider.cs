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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Triggering;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 为每张摘要表导出"来源数据变更 → 摘要片段标脏"的触发器。
    /// 无需注册：DataTriggerService 会扫描全部 AbstractDataTriggerProvider 的实现。
    /// </summary>
    internal sealed class DigestTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            List<IDataTrigger> triggers = new List<IDataTrigger>();

            foreach (Confluence confluence in runningContext.Service<IConfluenceService>().GetAll())
            {
                // 只处理摘要表；普通表是手工/装填驱动的汇合
                if (!confluence.IsDigest || !confluence.IsValidDefinition)
                {
                    continue;
                }

                // 按"被侦听的实体"分组：同一张来源表的多个数据源合并成一组触发器，
                // 避免为同一张表注册多份触发器造成重复触发；字段取并集。
                Dictionary<string, List<ConfluentSource>> byEntity
                    = new Dictionary<string, List<ConfluentSource>>(StringComparer.OrdinalIgnoreCase);

                foreach (ConfluentSource source in confluence.Sources)
                {
                    if (source.Disabled || string.IsNullOrEmpty(source.DigestStandardTimeFieldName))
                    {
                        continue;
                    }

                    List<ConfluentSource> group;
                    if (!byEntity.TryGetValue(source.ListenedEntityName, out group))
                    {
                        byEntity[source.ListenedEntityName] = group = new List<ConfluentSource>();
                    }

                    group.Add(source);
                }

                foreach (KeyValuePair<string, List<ConfluentSource>> pair in byEntity)
                {
                    try
                    {
                        AddTriggers(triggers, runningContext, confluence, pair.Key, pair.Value);
                    }
                    catch (Exception ex)
                    {
                        confluence.AddMessage(
                            "来源表“" + pair.Key + "”的摘要触发器未能注册：" + ex.Message);
                    }
                }
            }

            return triggers;
        }

        /// <summary>
        /// 为一张来源表注册三个触发器：新增 / 修改 / 删除。
        /// </summary>
        private static void AddTriggers(
            List<IDataTrigger> triggers,
            IRunningContext runningContext,
            Confluence confluence,
            string listenedEntityName,
            IList<ConfluentSource> sources)
        {
            Entity listenedEntity = runningContext.Service<IEntityService>().Get(listenedEntityName);

            List<EntityField> listenFields = new List<EntityField>();
            foreach (ConfluentSource source in sources)
            {
                listenFields.AddRange(source.GetListenEntityFields(listenedEntity));
            }

            // 标识必须确定性派生：同一配置每次启动都要得到相同的 Id
            Comb templateId = confluence.TargetBentity.Id.Xor(Comb.NewComb(listenedEntityName));
            Comb newId = templateId.Xor(Comb.NewComb(listenedEntityName, nameof(DataStatus.New)));
            Comb deleteId = templateId.Xor(Comb.NewComb(listenedEntityName, nameof(DataStatus.Deleting)));
            Comb modifyId = templateId.Xor(Comb.NewComb(listenedEntityName, nameof(DataStatus.Existing)));

            triggers.Add(new DigestDirtyTrigger(
                newId, confluence, sources, listenedEntityName, DataStatus.New));
            triggers.Add(new DigestDirtyTrigger(
                deleteId, confluence, sources, listenedEntityName, DataStatus.Deleting));

            if (listenFields.Count > 0)
            {
                JoinFieldBits joinFieldBits = new JoinFieldBits(listenedEntity);
                JoinEntityFieldBits root = joinFieldBits.EnsureRoot();
                root.AddRange(Distinct(listenFields));

                triggers.Add(new DigestDirtyTrigger(
                    modifyId, confluence, sources, listenedEntityName, root.Bits));
            }

            // listenFields 为空时"修改"无法侦听任何变化：这通常说明数据源没有配置任何转换
            if (listenFields.Count == 0)
            {
                confluence.AddMessage(
                    "来源表“" + listenedEntityName + "”没有可侦听的字段，修改数据不会标记摘要脏片段。");
            }
        }

        private static IList<EntityField> Distinct(IList<EntityField> fields)
        {
            List<EntityField> results = new List<EntityField>();
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (EntityField field in fields)
            {
                if (names.Add(field.Name))
                {
                    results.Add(field);
                }
            }

            return results;
        }
    }
}
