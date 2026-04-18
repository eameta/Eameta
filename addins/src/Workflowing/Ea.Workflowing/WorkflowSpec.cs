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

using Ea.Authorization;
using Ea.Data;
using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 流程规格，即流程全局配置
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("17989603-c2ab-469b-be04-7ce0944dc882")] //03969817abc29b46be047ce0944dc882
    public sealed class WorkflowSpec: AbstractSingletonMetaModel
    {
        private WorkflowSpecUserCollection users;

        /// <summary>
        /// 
        /// </summary>
        public WorkflowSpecUserCollection Users
        {
            get => users ??= new WorkflowSpecUserCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public JsonDictionary GetJson(IRunningContext runningContext)
        {
            JsonDictionary jsonRoot = new JsonDictionary();
            jsonRoot.Add(nameof(Users), Users.GetJson(runningContext));
            return jsonRoot;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (Users.Count == 0)
            {
                foreach(string entityName in runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(UserEntityTag.NAME))
                {
                    Users.Add(new WorkflowSpecUser() { EntityName = entityName });
                }
            }

            foreach (var user in Users)
            {
                user.Initialize(runningContext);
            }
        }
    }
}
