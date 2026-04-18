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
using Ea.Json;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 转移
    /// </summary>
    public abstract class Transition : SecondaryMetaModelWithDisplayNameCombIdentified
    {
        private Comb toActivityId;

        private Activity parent;
        private Activity toActivity;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Comb FromActivityId
        {
            get { return Parent.Id; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Activity FromActivity
        {
            get { return Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ToActivityId
        {
            get { return toActivityId; }
            set
            {
                toActivityId = value;
                toActivity = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Activity ToActivity
        {
            get { return toActivity ??= Workflow.Activities.NullSafeGet(ToActivityId); }
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        /// <returns></returns>
        [XmlIgnore]
        public virtual string Error
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Activity Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Workflow Workflow
        {
            get { return Parent?.Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public int Index
        {
            get => Parent?.Transitions.IndexOf(this) ?? -1;
        }

        #region 初始化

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

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Activity.Transitions), Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnDeleting(IRunningContext runningContext)
        {
            base.OnDeleting(runningContext);

            if (!ToActivity.IsJoin())
            {
                throw new WorkflowException("无法删除非空分支，因为当前分支还有节点！");
            }
        }
    }
}