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
using System.Globalization;
using System.Text;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractChildBfield : Bfield
    {
        private EntityChild entityChild;
        private Bentity childBentity;
        private IList<EntityItem> entityItems;

        /// <summary>
        /// 
        /// </summary>
        public string EntityChildName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityChild EntityChild
        {
            get { return entityChild; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity ChildBentity
        {
            get{ return childBentity;}
        }

        /// <summary>
        /// 优先级数（用于逆序排序）
        /// </summary>
        public string PriorityBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool EnableOrdering
        {
            get => false;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsEmptiable
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 获取优先级数字段（用于逆序排序）
        /// </summary>
        public AbstractFieldBfield NullSafeGetPriorityBfield(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(PriorityBfieldName))
            {
                return null;
            }

            return runningContext.Service<IBentityService>().Get(EntityChild.ChildEntityName).Fields.Get<AbstractFieldBfield>(PriorityBfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public OrderCollection GetOrders(IRunningContext runningContext)
        {
            OrderCollection orders = new OrderCollection();
            AbstractFieldBfield priorityBfield = NullSafeGetPriorityBfield(runningContext);
            if (priorityBfield != null)
            {
                orders.Add(Order.Desc(priorityBfield.EntityField.ToExpression()));
            }
            if (ChildBentity.Entity.HasIdField)
            {
                orders.Add(Order.Asc(ChildBentity.Entity.IdField.ToExpression()));
            }
            return orders;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="hostId"></param>
        /// <returns></returns>
        public List<Edata> InquiryAll(IRunningContext runningContext, Comb hostId)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(ChildBentity.EntityName)
                .Add(VariableExpression.Eq(EntityChild.ChildSicite.LocalIdFieldName, hostId))
                .AddOrder(GetOrders(runningContext));
            return Inquiry.List(criteria, null);
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void Initialize( IRunningContext runningContext, BentityConfigurator configurator )
        {
            base.Initialize( runningContext, configurator );

            entityChild = Parent.Entity.Children[EntityChildName];
            configurator.TryGet(entityChild.ChildEntityName, out childBentity);

            // 子表也可以影响某些实体字段，比如：数量，Hash值等。但这些字段不属于子表字段，而是单独的字段。
            entityItems = new List<EntityItem>(new EntityItem[] { entityChild }).AsReadOnly();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override IList<EntityField> EntityFields
        {
            get { return EmptyEntityFields; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override IList<EntityItem> EntityItems
        {
            get { return entityItems; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, Edata data, string formatString)
        {
            // 获取子表摘要
            List<Edata> subtables = EntityChild.NegativeJoinSequence.Inquiry(runningContext.Actuator<IDao>(), data, null);
            return subtables.Count.ToString(CultureInfo.InvariantCulture);
        }
    }
}
