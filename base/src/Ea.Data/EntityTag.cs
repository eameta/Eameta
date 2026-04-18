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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("6f809b03-4e2e-4b6c-89f6-b5c14323df17")] //039b806f2e4e6c4b89f6b5c14323df17
    public sealed class EntityTag: PrimaryMetaModelWithDisplayName, IEntityTag
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = $"Data{MetaUtil.PATH_SEPARATOR}EntityTag";

        /// <summary>
        /// 名称前缀
        /// </summary>
        public const string PREFIX = "M_";

        private string localName;
        private string name;

        /// <summary>
        /// 标签名称
        /// </summary>
        public string Name
        {
            get => name ??= PREFIX + LocalName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string LocalName
        {
            get => localName;
            set
            {
                localName = value;
                name = null;
            }
        }

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string IEntityTag.GetDisplayName(IRunningContext runningContext)
        {
            return DisplayName.Get(runningContext);
        }

        /// <summary>
        /// 父标签
        /// </summary>
        public string Parent
        {
            get;
            set;
        }

        /// <summary>
        /// 指定实体表是否与标签匹配（即该实体表是否可以选用本标签）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool IEntityTag.IsMatch(IRunningContext runningContext, Entity entity)
        {
            return IsMatch(runningContext, entity);
        }

        /// <summary>
        /// 指定实体表是否与标签匹配（即该实体表是否可以选用本标签）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        private bool IsMatch(IRunningContext runningContext, Entity entity)
        {
            return entity.HasIdField;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, LocalName);
        }

        /// <summary>
        /// 不采用动态表达式资源，因为动态表达式资源依赖表、表规格等
        /// </summary>
        protected override bool IsDynamicExpressionResource => false;
    }
}
