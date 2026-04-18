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

using Ea.Authentication;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c5b98303-2f70-49e2-bb7c-ffcc1612e21c")] //0383b9c5702fe249bb7cffcc1612e21c
    public sealed class EntityJoins : PrimaryMetaModel
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @"Data\EntityJoins";

        private EntityJoinCollection items;

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Entity Entity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityJoinCollection Items
        {
            get => items ??= new EntityJoinCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Entity = runningContext.Service<IEntityService>().Get(EntityName);

            List<string> errors = new List<string>();
            foreach(EntityJoin entityJoin in Items)
            {
                try
                {
                    entityJoin.Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    errors.Add(entityJoin.JoinPrefix);
                    Logger.Warn($"Fail to initialize EntityJoin {EntityName}.{entityJoin.JoinPrefix}.", ex);
                }
            }

            // 删除错误的常用关联
            foreach(string error in errors)
            {
                Items.Remove(error);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Formatter.String(runningContext.Kernel, UsualTextTemplate.Dot0_1, GetType(), Entity.GetDesigningDisplayName(runningContext));
        }
    }
}
