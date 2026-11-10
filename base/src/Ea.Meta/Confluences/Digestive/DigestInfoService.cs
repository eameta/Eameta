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
using System.Reflection;
using Ea.Data;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要信息服务。
    /// 状态表未配置或不可用时只记日志并关闭摘要功能，绝不阻塞普通表汇合与平台启动。
    /// </summary>
    [Service(typeof(IDigestInfoService), typeof(IConfluenceService), typeof(IBentitySpecService))]
    internal sealed class DigestInfoService : AbstractService, IDigestInfoService
    {
        private static readonly ILogger logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Dictionary<string, DigestInfo> dictionary
            = new Dictionary<string, DigestInfo>(StringComparer.OrdinalIgnoreCase);

        private bool isAvailable;

        /// <summary>
        /// 
        /// </summary>
        public bool IsAvailable
        {
            get { return this.isAvailable; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);

            this.dictionary = new Dictionary<string, DigestInfo>(StringComparer.OrdinalIgnoreCase);
            this.isAvailable = false;

            DigestSectionSchema schema;
            try
            {
                schema = DigestSectionSchema.TryGet(runningContext);
            }
            catch (Exception ex)
            {
                logger.Error("读取摘要片段状态表规格失败，摘要功能已关闭。", ex);
                return;
            }

            if (schema == null)
            {
                logger.Info("未配置摘要片段状态表（DigestSectionBentitySpec），摘要功能已关闭。");
                return;
            }

            IDigestSectionStore store = new BentitySpecDigestSectionStore(schema);

            IList<Edata> all;
            try
            {
                all = store.LoadAll(runningContext);
            }
            catch (Exception ex)
            {
                logger.Error("读取摘要片段状态表失败，摘要功能已关闭。表：" + schema.EntityName, ex);
                return;
            }

            Dictionary<string, List<Edata>> grouped
                = new Dictionary<string, List<Edata>>(StringComparer.OrdinalIgnoreCase);

            foreach (Edata data in all)
            {
                string entityName = data.GetString(schema.FieldEntityName);
                if (string.IsNullOrEmpty(entityName))
                {
                    continue;
                }

                List<Edata> group;
                if (!grouped.TryGetValue(entityName, out group))
                {
                    grouped[entityName] = group = new List<Edata>();
                }

                group.Add(data);
            }

            foreach (KeyValuePair<string, List<Edata>> pair in grouped)
            {
                this.TryAdd(runningContext, store, pair.Key, pair.Value);
            }

            // 已定义但还没有任何状态行的摘要表也要建摘要信息
            foreach (Confluence confluence in runningContext.Service<IConfluenceService>().GetAll())
            {
                if (confluence.IsDigest && confluence.IsValidDefinition && !this.dictionary.ContainsKey(confluence.TargetEntityName))
                {
                    this.TryAdd(runningContext, store, confluence.TargetEntityName, null);
                }
            }

            this.isAvailable = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<DigestInfo> GetAll()
        {
            return this.dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public DigestInfo Get(string entityName)
        {
            DigestInfo digestInfo;

            if (!string.IsNullOrEmpty(entityName) && this.dictionary.TryGetValue(entityName, out digestInfo))
            {
                return digestInfo;
            }

            return null;
        }

        private void TryAdd(
            IRunningContext runningContext,
            IDigestSectionStore store,
            string entityName,
            IList<Edata> initials)
        {
            try
            {
                Confluence confluence = runningContext.Service<IConfluenceService>().Get(entityName);
                if (!confluence.IsDigest || confluence.IsValidDefinition == false)
                {
                    return;
                }

                this.dictionary[entityName] = new DigestInfo(confluence, store, initials);
            }
            catch (Exception ex)
            {
                // 单张摘要表失败不影响其它表
                logger.Error("构建摘要信息失败。表：" + entityName, ex);
            }
        }
    }
}
