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
using Ea.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractGroupBySection: SecondaryMetaModelWithDisplayNameCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public GroupBy Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Parent;

        /// <summary>
        /// 排序方向
        /// </summary>
        public OrderDirection? OrderDirection
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(TextAlign.Auto)]
        public virtual TextAlign TextAlign
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public int Index
        {
            get;
            internal set;
        }

        /// <summary>
        /// 是否锁定排序（非自由排序时，必须按分组项排序来保证合并同类项）
        /// </summary>
        [XmlIgnore]
        public bool IsLockOrder
        {
            get;
            internal set;
        }

        /// <summary>
        /// 是否支持排序
        /// </summary>
        [XmlIgnore]
        public bool IsSupportOrder
        {
            get => !IsLockOrder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public abstract object GetValue(IRunningContext runningContext, Edata data);

        /// <summary>
        /// 
        /// </summary>
        public abstract ICollection<GroupByItem> Items
        {
            get;
        }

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

        #region 模型相关方法

        /// <summary>
        /// 
        /// </summary>
        protected abstract string ContainerName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(ContainerName, Plain.Serialize(Id));
        }

        #endregion
    }
}
