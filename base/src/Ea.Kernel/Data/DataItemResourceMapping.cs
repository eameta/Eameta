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

using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9d6d7a03-6da8-4ccc-9e8c-e0b416059e7d")] //037a6d9da86dcc4c9e8ce0b416059e7d
    public sealed class DataItemResourceMapping: SecondaryMetaModelWithCombIdentified
    {
        private bool isMulti;
        private Comb mappedOwnerId;
        private Type mappedType;
        private string mappedItemKey;
        private Comb ownerId;
        private string itemKey;

        private string mappedContainerKey;
        private string mappedGlobalName;
        private string containerKey;
        private string globalName;

        /// <summary>
        /// 
        /// </summary>
        public bool IsMulti
        {
            get => isMulti;
            set
            {
                isMulti = value;
                globalName = null;
                mappedGlobalName = null;
            }
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public Type MappedType
        {
            get { return mappedType ?? typeof(object); }
            set
            {
                mappedType = value;
                containerKey = null;
                globalName = null;
                mappedContainerKey = null;
                mappedGlobalName = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb MappedOwnerId
        {
            get { return mappedOwnerId; }
            set
            {
                mappedOwnerId = value;
                mappedGlobalName = null;
            }
        }

        /// <summary>
        /// 映射后数据项标识
        /// </summary>
        [XmlIgnoreValue("")]
        public string MappedItemKey
        {
            get { return mappedItemKey; }
            set
            {
                mappedItemKey = value;
                mappedContainerKey = null;
                mappedGlobalName = null;
            }
        }

        /// <summary>
        /// 映射后容器中的唯一标识（多数据项和单数据项的容器不同，所以标识可以相同）
        /// </summary>
        public string MappedContainerKey
        {
            get { return mappedContainerKey ??= DataItemResource.BuildContainerKey(MappedType, MappedItemKey); }
        }

        /// <summary>
        /// 映射后容器中的全局标识
        /// </summary>
        public string MappedGlobalName
        {
            get { return mappedGlobalName ??= DataItemResource.BuildGlobalNameInternal(IsMulti, MappedOwnerId, MappedType, MappedItemKey); }
        }

        /// <summary>
        /// 拥有者标识，为Comb.Empty表示任意匹配
        /// </summary>
        public Comb OwnerId
        {
            get => ownerId;
            set
            {
                ownerId = value;
                globalName = null;
            }
        }

        /// <summary>
        /// 数据项标识
        /// </summary>
        [XmlIgnoreValue("")]
        public string ItemKey
        {
            get { return itemKey ?? String.Empty; }
            set
            {
                itemKey = value;
                containerKey = null;
                globalName = null;
            }
        }

        /// <summary>
        /// 在本层容器中的唯一标识（多数据项和单数据项的容器不同，所以标识可以相同）
        /// </summary>
        public string ContainerKey
        {
            get { return containerKey ??= DataItemResource.BuildContainerKey(MappedType, ItemKey); }
        }

        /// <summary>
        /// 
        /// </summary>
        public string GlobalName
        {
            get { return globalName ??= DataItemResource.BuildGlobalName(IsMulti, OwnerId, MappedType, ItemKey); }
        }

        /// <summary>
        /// 表达式（与数据资源项任选其一，有表达式时优先用表达式，否则用数据资源项）
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 是否为表达式
        /// </summary>
        public bool IsExpression
        {
            get => !Expression.IsNullOrEmpty(Expression);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(IsMulti ? nameof(DataResourceMapping.MultiItems): nameof(DataResourceMapping.Items), ContainerKey);
        }
    }
}
