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
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class QueryItem: SecondaryMetaModelWithDisplayNameCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public QueryItem(): this(false)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isMetaModel"></param>
        protected QueryItem(bool isAuto)
        {
            IsAutoModel = isAuto;
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsMetaModel => true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsShortcut
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IsNormal
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityQuery Parent
        {
            get => (BentityQuery)ParentModel;
            set => SetParentMetaModel(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext)
        {
            string displayName = DisplayName.Get(runningContext);
            return string.IsNullOrEmpty(displayName) ? InnerGetDisplayName(runningContext) : displayName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract string InnerGetDisplayName(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BentityQuery.Items), Id);
        }
    }
}
