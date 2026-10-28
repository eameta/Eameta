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
using System.Runtime.InteropServices;
using Ea.Data.Listening;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(DataListening))]
    [XmlSerializable]
    [GuidAttribute("c4d57403-c981-42b2-abab-78a49b764ae3")] //0374d5c481c9b242abab78a49b764ae3
    public sealed class BentityTriggerSpecification : SecondaryMetaModel
    {
        private Comb triggerId;
        private bool enabled = true;

        private IDataTrigger trigger;
        private BentityTriggerSpecificationCollection container;

        /// <summary>
        /// 触发器标识
        /// </summary>
        public Comb TriggerId
        {
            get { return triggerId; }
            set { triggerId = value; }
        }

        /// <summary>
        /// 启用
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool Enabled
        {
            get { return enabled; }
            set { enabled = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IDataTrigger Trigger
        {
            get { return trigger; }
            internal set { trigger = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IPrimaryMetaModel SourceMetaModel
        {
            get => Trigger?.SourceMetaModel;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityTriggerSpecificationCollection Container
        {
            get { return container; }
            internal set
            {
                container = value;
                SetParentMetaModel(value == null ? null : value.Owner);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Trigger != null ? Trigger.GetDesigningDisplayName(runningContext) : base.InnerGetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(Container.PropertyName, TriggerId);
        }
    }
}