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

using Ea.Authorization;
using Ea.Authorization.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 分组报表
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("4f377f03-cab9-4750-9266-0399abd24255")] //037f374fb9ca504792660399abd24255
    public sealed class GroupBy : PrimaryMetaModelWithDisplayNameCombIdentified
    {
        private GroupByColumnCollection columns;
        private GroupByValueCollection values;

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb PurviewPointId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public PurviewPoint PurviewPoint
        {
            get;
            private set;
        }

        /// <summary>
        /// 启用自由排序
        /// </summary>
        public bool EnableFreeOrder
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Module Module
        {
            get => PurviewPoint?.Module ?? Bentity.Module;
        }

        /// <summary>
        /// 
        /// </summary>
        public GroupByColumnCollection Columns
        {
            get => columns ??= new GroupByColumnCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        public GroupByValueCollection Values
        {
            get => values ??= new GroupByValueCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool HasAggregation
        {
            get;
            private set;
        }

        /// <summary>
        /// 启用总计
        /// </summary>
        [XmlIgnore]
        public bool EnableTotal
        {
            get;
            private set;
        }

        /// <summary>
        /// 启用小计
        /// </summary>
        [XmlIgnore]
        public bool EnableSubtotal
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AbstractGroupBySection GetSection(Comb id)
        {
            if (Columns.TryGet(id, out GroupByColumn column))
            {
                return column;
            }

            return Values.Get(id);
        }

        /// <summary>
        /// 转换为数据资源项规格数组
        /// </summary>
        /// <returns></returns>
        public object[] ToSpecs()
        {
            return new object[] { this, Bentity, Bentity.Entity };
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IDictionary<string, Entity> JoinEntities
        {
            get;
            private set;
        }

        /// <summary>
        /// 全局聚合项表达式，包括总合计、总计数（已转换为普通聚合，方便直接使用）
        /// </summary>
        [XmlIgnore]
        public IList<Expression> AggregationAllExpressions
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Bentity = runningContext.Service<IBentityService>().Get(EntityName);
            if (!PurviewPointId.IsEmpty)
            {
                PurviewPoint = runningContext.Service<IPurviewPointService>().Get(PurviewPointId);
            }
            Columns.InternalInitialize(runningContext);
            Values.InternalInitialize(runningContext);

            JoinEntities = new Dictionary<string, Entity>();
            bool hasColumnSubtotal = false;
            foreach (GroupByColumn column in Columns)
            {
                foreach(GroupByItem item in column.Items)
                {
                    ProcessItem(runningContext, item);
                }
                if (column.IsSubtotal)
                {
                    // 支持小计且不是最后一个分组列
                    hasColumnSubtotal = true;
                }
                if (!EnableFreeOrder && !column.IsLast)
                {
                    // 非自由排序时，除最后一个分组项外，其余分组项都应锁定排序
                    column.IsLockOrder = true;
                }
            }

            AggregationAllExpressions = new List<Expression>();
            bool hasValueSubtotal = false;
            foreach(GroupByValue value in Values)
            {
                ((List<Expression>)AggregationAllExpressions).AddRange(value.AggregationAllExpressions);
                if (value.EnableTotal)
                {
                    EnableTotal = true;
                }
                if (value.EnableSubtotal)
                {
                    hasValueSubtotal = true;
                }
                if (value.HasAggregation)
                {
                    HasAggregation = true;
                }
            }

            EnableSubtotal = hasColumnSubtotal && hasValueSubtotal;
            AggregationAllExpressions = CUtil.Unique(AggregationAllExpressions).AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expression"></param>
        private void ProcessItem(IRunningContext runningContext, GroupByItem item)
        {
            if (!String.IsNullOrEmpty(item.JoinPrefix))
            {
                JoinEntities[item.JoinPrefix] = item.Field.Parent;
            }
        }

        /// <summary>
        /// 准备排序条件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryOrders"></param>
        public void PrepareOrders(IRunningContext runningContext, QueryOrders queryOrders)
        {
            // 自由排序时，不需要准备初始排序
            if (EnableFreeOrder)
            {
                return;
            }

            int index = 0;
            foreach (GroupByColumn column in Columns)
            {
                if (!column.IsSupportOrder || column.Items.Count > 1 || !column.IsLockOrder)
                {
                    continue;
                }

                GroupByItem groupByItem = column.Items.First();
                OrderDirection? direction;
                int orderIndex, ordinal;
                (direction, orderIndex, ordinal) = queryOrders.GetDirection(groupByItem);
                if (direction == null)
                {
                    queryOrders.Asc(groupByItem, index);
                }
                index++;
            }
        }

        /// <summary>
        /// 分组报表定义根路径
        /// </summary>
        public const string META_PATH = "Data" + MetaUtil.PATH_SEPARATOR + "GroupBy";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, Id.ToString());
        }
    }
}
