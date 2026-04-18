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
using Ea.Workflowing.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Ea.Workflowing
{
    /// <summary>
    /// 人工活动参与人
    /// </summary>
    public abstract class ManualActivityParticipant: SecondaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ManualActivityParticipantCollection Container
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ManualActivity Parent
        {
            get => Container.Owner;
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 估值计算出实际的参与人
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="activityInstance"></param>
        /// <returns></returns>
        public ICollection<DataKey> Evaluate(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance activityInstance)
        {
            List<DataKey> dataKeys = new List<DataKey>();
            Evaluate(runningContext, dataKeys, activityInstance);
            return dataKeys;
        }

        /// <summary>
        /// 估值计算出实际的参与人
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKeys"></param>
        /// <param name="activityInstance"></param>
        protected virtual void Evaluate(IRunningContext runningContext, List<DataKey> dataKeys, ActivityInstance activityInstance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            if (Container == null)
            {
                throw new InvalidOperationException($"Cannot invoke initialize method, because {nameof(Container)} is null.");
            }
            InitializeImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeImpl(IRunningContext runningContext)
        {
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
