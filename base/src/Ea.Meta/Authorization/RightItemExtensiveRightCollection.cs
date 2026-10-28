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
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class RightItemExtensiveRightCollection<T>: RightItemRightCollection<T>, IRightItemExtensiveRights where T: RightItemExtensiveRight
    {
        private readonly ModuleRight owner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        protected RightItemExtensiveRightCollection(ModuleRight owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public ModuleRight Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnAdded(T item)
        {
            item.Container = this;
        }
    }
}
