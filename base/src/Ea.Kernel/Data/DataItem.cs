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
using System.Diagnostics;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItem
    {
        private readonly Type type;
        private readonly string itemKey;
        private readonly string containerKey;
        private readonly object value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        internal DataItem(Type type, string itemKey, object value)
        {
            Debug.Assert(type != null);
            Debug.Assert(value != null);
            this.type = type;
            this.itemKey = itemKey ?? String.Empty;
            containerKey = DataItemResource.BuildContainerKey(type, itemKey);
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ItemKey
        {
            get { return itemKey; }
        }

        /// <summary>
        /// 容器标识
        /// </summary>
        public string ContainerKey
        {
            get { return containerKey; }
        }

        /// <summary>
        /// 
        /// </summary>
        public object Value
        {
            get { return value; }
        }
    }
}