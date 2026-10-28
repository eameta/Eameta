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
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDataResourceItemRequirementAttribute: Attribute
    {
        private readonly bool multi;
        private readonly Type type;
        private readonly string name;
        private readonly string itemKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="itemKey"></param>
        protected AbstractDataResourceItemRequirementAttribute(bool multi, Type type, string name, string itemKey)
        {
            this.multi = multi;
            this.type = type;
            this.name = name;
            this.itemKey = itemKey;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Multi
        {
            get { return multi; }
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
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ItemKey
        {
            get { return itemKey; }
        }
    }
}
