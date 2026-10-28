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
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(BentityTriggerSpecification))]
    public sealed class BentityTriggerSpecificationCollection : IEnumerable<BentityTriggerSpecification>, IXmlEnumerable, IReorderable
    {
        private readonly BentityTriggersSpecification owner;
        private readonly DataTriggerStage stage;
        private readonly string propertyName;
        private readonly List<BentityTriggerSpecification> list = new List<BentityTriggerSpecification>();
        private readonly Dictionary<Comb, BentityTriggerSpecification> dictionary = new Dictionary<Comb, BentityTriggerSpecification>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="propertyName"></param>
        /// <param name="stage"></param>
        internal BentityTriggerSpecificationCollection(BentityTriggersSpecification owner, string propertyName, DataTriggerStage stage)
        {
            this.owner = owner;
            this.propertyName = propertyName;
            this.stage = stage;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityTriggersSpecification Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get { return propertyName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataTriggerStage Stage
        {
            get { return stage; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="triggerSpecification"></param>
        public void Add(BentityTriggerSpecification triggerSpecification)
        {
            ArgumentValidation.CheckNull(nameof(triggerSpecification), triggerSpecification);
            InnerAdd(triggerSpecification);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="triggerSpecification"></param>
        private void InnerAdd(BentityTriggerSpecification triggerSpecification)
        {
            triggerSpecification.Container = this;
            dictionary.Add(triggerSpecification.TriggerId, triggerSpecification);
            list.Add(triggerSpecification);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((BentityTriggerSpecification) item);
        }

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<BentityTriggerSpecification> IEnumerable<BentityTriggerSpecification>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region IReorderable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool IReorderable.Move(int start, int count, int target)
        {
            return CUtil.Move(list, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        void IReorderable.Reorder(int[] originalPositions)
        {
            CUtil.Reorder(list, originalPositions);
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            List<BentityTriggerSpecification> removings = new List<BentityTriggerSpecification>();
            foreach(BentityTriggerSpecification triggerSpecification in list)
            {
                if (triggerSpecification.Trigger == null)
                {
                    removings.Add(triggerSpecification);
                }
            }

            if (removings.Count == 0)
            {
                return;
            }

            foreach (BentityTriggerSpecification removing in removings)
            {
                dictionary.Remove(removing.TriggerId);
                list.Remove(removing);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="trigger"></param>
        internal void RegisterTrigger(IDataTrigger trigger)
        {
            BentityTriggerSpecification triggerSpecification;
            if (!dictionary.TryGetValue(trigger.Id, out triggerSpecification))
            {
                triggerSpecification = new BentityTriggerSpecification();
                triggerSpecification.TriggerId = trigger.Id;
                InnerAdd(triggerSpecification);
            }
            triggerSpecification.Trigger = trigger;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void Trigger(IRunningContext runningContext, Edata data)
        {
            InternalTrigger(runningContext, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        internal void InternalTrigger(IRunningContext runningContext, Edata data)
        {
            foreach(BentityTriggerSpecification triggerSpecification in list)
            {
                if (!triggerSpecification.Enabled)
                {
                    continue;
                }
                triggerSpecification.Trigger.Trigger(runningContext, data);
            }
        }
    }
}
