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

using Ea.Meta;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(OptionalActionSet), false)]
    public sealed class OptionalActionSetCollection : AbstractCombIdentifiedSecondaryMetaModelEnumerable<OptionalActionSet>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="propertyName"></param>
        internal OptionalActionSetCollection(Workflow owner, string propertyName)
        {
            Owner = owner;
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public Workflow Owner
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnAdded(OptionalActionSet item)
        {
            base.OnAdded(item);
            item.Container = this;
            item.SetParentMetaModel(Owner);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            foreach (var optionalActionSet in this)
            {
                optionalActionSet.Initialize(runningContext);
            }
        }
    }
}
