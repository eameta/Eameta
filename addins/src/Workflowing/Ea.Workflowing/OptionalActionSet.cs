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

using Ea.Acting;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 可选动作集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e2479603-2a63-4db8-b9e7-97f48a77c1cc")] //039647e2632ab84db9e797f48a77c1cc
    public sealed class OptionalActionSet: SecondaryMetaModelWithDisplayNameCombIdentified
    {
        private ActionSet actionSet;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public OptionalActionSetCollection Container
        {
            get;
            internal set;
        }

        /// <summary>
        /// 动作集
        /// </summary>
        public ActionSet ActionSet
        {
            get => actionSet ?? SetActionSet(new ActionSet());
            set => SetActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ActionSet);
            }
            actionSet = value;
            return actionSet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            ActionSet.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(Container.PropertyName, Id);
        }
    }
}
