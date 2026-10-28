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

using Ea.Authentication;
using Ea.Data.Aggregative;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 字段子表规约，包括：统计规约、其它规约（Hash、条件取值）
    /// </summary>
    /// <remarks>
    /// <list type="number">
    /// <item>统计规约：合计、极值、平均 - 数值类字段</item>
    /// <item>统计规约：极值 - 日期时间字段</item>
    /// <item>统计规约：计数 - 无字段</item>
    /// <item>其它规约：Hash - 所有类型字段</item>
    /// <item>其它规约：条件取值 - 与所属字段赋值匹配的字段</item>
    /// </list>
    /// </remarks>
    [XmlSerializable]
    [GuidAttribute("c6d57403-0279-4835-b462-3b6daa6abeb7")] //0374d5c679023548b4623b6daa6abeb7
    public sealed class BfieldChildAggregation: IXmlIgnoreDynamic
    {
        private AggregateMethod method;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractNativeBfield Parent
        {
            get;
            internal set;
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
        /// 子表字段
        /// </summary>
        public string ChildBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 规约方式
        /// </summary>
        public AggregateMethod Method
        {
            get { return method; }
            set
            {
                method = value;
                if (method == AggregateMethod.Count || method == AggregateMethod.Customized)
                {
                    ChildBentityBfieldName = null;
                }
            }
        }

        /// <summary>
        /// 子表聚合字段
        /// </summary>
        public string ChildBentityBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 子表聚合字段集
        /// </summary>
        public string[] ChildBentityBfieldNames
        {
            get;
            set;
        }

        /// <summary>
        /// 自定义聚合表达式
        /// </summary>
        public Expression CustomizedAggregateExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 子表数据筛选条件
        /// </summary>
        public Expression ChildFilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 子表数据排序条件
        /// </summary>
        public OrderCollection ChildOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractChildBfield ChildBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 子表聚合字段
        /// </summary>
        public AbstractNativeBfield ChildBentityBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 子表聚合字段集
        /// </summary>
        public AbstractNativeBfield[] ChildBentityBfields
        {
            get;
            private set;
        }

        /// <summary>
        /// 子表聚合实体字段集
        /// </summary>
        public IList<EntityField> ChildEntityFields
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get { return String.IsNullOrEmpty(ChildBfieldName) || Method == AggregateMethod.None; }
        }

        #region 设计提示

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesignPrompt(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;

            StringBuilder builder = new StringBuilder();

            if (Method == AggregateMethod.Customized)
            {
                builder.AppendFormat("[{0}]", ChildBfield.DisplayName.Get(runningContext))
                    .Append(CustomizedAggregateExpression);
            }
            else
            {
                builder.AppendFormat("[{0}]", ChildBfield.DisplayName.Get(runningContext))
                    .Append(kernel.Resource.GetString(Method));
                if (ChildBentityBfield != null)
                {
                    builder.AppendFormat("({0})", ChildBentityBfield.DisplayName.Get(runningContext));
                }
            }

            return builder.ToString();
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        internal void InternalInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            ChildBfield = Parent.Parent.Get(ChildBfieldName).As<AbstractChildBfield>();

            // 确保子表已初始化
            if (!ChildBfield.ChildBentity.IsInitialized)
            {
                ChildBfield.ChildBentity.Initialize(runningContext, runningContext.Service<IEntityService>().Configurator.Get, configurator);
            }

            if (Method == AggregateMethod.None)
            {
                throw new ArgumentException("规约方式不能为空");
            }

            if (!string.IsNullOrEmpty(ChildBentityBfieldName))
            {
                // 单个字段的情况
                ChildBentityBfield = ChildBfield.ChildBentity.Get(ChildBentityBfieldName).As<AbstractNativeBfield>();
                ChildEntityFields = ChildBentityBfield.EntityFields;
            }
            else if (ChildBentityBfieldNames != null && ChildBentityBfieldNames.Length > 0)
            {
                // 多个字段的情况
                List<AbstractNativeBfield> bfields = new List<AbstractNativeBfield>(ChildBentityBfieldNames.Length);
                List<EntityField> fields = new List<EntityField>();
                foreach(string bfieldName in ChildBentityBfieldNames)
                {
                    AbstractNativeBfield bfield = ChildBfield.ChildBentity.Fields.Get<AbstractNativeBfield>(bfieldName);
                    bfields.Add(bfield);
                    fields.AddRange(bfield.EntityFields);
                }
                ChildBentityBfields = bfields.ToArray();

                fields.Sort((field1, field2) => string.CompareOrdinal(field1.Name, field2.Name));
                ChildEntityFields = fields.AsReadOnly();
            }
            else
            {
                // 无字段的情况
                if (Method != AggregateMethod.Count)
                {
                    // 仅计数支持无字段
                    throw new ArgumentException("子表字段不能为空");
                }

                ChildBentityBfields = new AbstractNativeBfield[0];
                ChildEntityFields = new List<EntityField>();
            }
        }

        #endregion

        #region 获取侦听字段（按主表的角度）

        /// <summary>
        /// 获取侦听字段（按主表的角度）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal JoinFieldBits GetDependentFields(IRunningContext runningContext)
        {
            Entity entity = Parent.Parent.Entity;

            JoinFieldBits dependentFields = new JoinFieldBits(entity);
            if (IsEmpty)
            {
                return dependentFields;
            }

            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            ExpressionResource expressionResource = Parent.ExpressionResource;
            if (Precondition != null && !Precondition.IsEmpty)
            {
                dependentFields.Merge(EntityVariable.GetFieldBits(entityConfigurator, expressionResource, Parent.Parent.SourcePrefix, Precondition));
            }

            // 子表筛选条件
            if (!Expression.IsNullOrEmpty(ChildFilterCondition))
            {
                foreach (EntityField field in EntityVariable.GetFields(entityConfigurator, ChildBfield.ChildBentity.Entity.ExpressionResource, ChildBfield.ChildBentity.Entity.SourcePrefix, ChildFilterCondition))
                {
                    dependentFields.Add(new JoinField(ChildBfield.EntityChild.NegativeJoinSequence, field));
                }
            }

            if (Method == AggregateMethod.Customized)
            {
                if (CustomizedAggregateExpression != null && !CustomizedAggregateExpression.IsEmpty)
                {
                    dependentFields.Merge(EntityVariable.GetFieldBits(entityConfigurator, expressionResource, ChildBfield.EntityChild.NegativeJoinSegment.ToString(), CustomizedAggregateExpression));
                }
            }
            else if (Method == AggregateMethod.Count)
            {
                if (ChildBfield.ChildBentity.Entity.HasIdField)
                {
                    dependentFields.Add(new JoinField(ChildBfield.EntityChild.NegativeJoinSequence, ChildBfield.ChildBentity.Entity.IdField));
                }
            }
            else if (Method == AggregateMethod.Hash)
            {
                if (ChildBentityBfields == null || ChildBentityBfields.Length == 0)
                {
                    // 子表全部字段
                    foreach (EntityField entityField in ChildBfield.ChildBentity.Entity.Fields)
                    {
                        dependentFields.Add(new JoinField(ChildBfield.EntityChild.NegativeJoinSequence, entityField));
                    }
                }
                else
                {
                    // 指定字段
                    foreach(EntityField entityField in ChildEntityFields)
                    {
                        dependentFields.Add(new JoinField(ChildBfield.EntityChild.NegativeJoinSequence, entityField));
                    }
                }
            }
            else if (Method == AggregateMethod.Fetch)
            {
                if (ChildOrders != null && ChildOrders.Count > 0)
                {
                    ExpressionResource er = ChildBfield.ChildBentity.Entity.ExpressionResource;
                    string sourcePrefix = ChildBfield.ChildBentity.Entity.SourcePrefix;
                    foreach (Order order in ChildOrders)
                    {
                        foreach (EntityField field in EntityVariable.GetFields(entityConfigurator, er, sourcePrefix, order.Expression))
                        {
                            dependentFields.Add(new JoinField(ChildBfield.EntityChild.NegativeJoinSequence, field));
                        }
                    }
                }
            }
            else
            {
                // 指定字段
                foreach (EntityField entityField in ChildEntityFields)
                {
                    dependentFields.Add(new JoinField(ChildBfield.EntityChild.NegativeJoinSequence, entityField));
                }
            }

            return dependentFields;
        }

        #endregion

        #region 计算

        /// <summary>
        /// 计算
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        internal void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            AbstractNativeBfield bfield = Parent;
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, bfield.ExpressionResource);
            expressionContext.VariableSources.Set(bfield.Parent.SourcePrefix, data);

            if (!Expression.IsNullOrEmpty(Precondition) && !Precondition.Evaluate<bool>(runningContext, expressionContext))
            {
                return;
            }

            // TODO: 这里可以判断是否要强制加载

            if (Method == AggregateMethod.Customized)
            {
                // 暂时不支持自定义表达式
                throw new NotSupportedException();
            }

            ICollection<Edata> childDataList = new DataIslandInquiry(runningContext).GetJoinings(runningContext, data.DataKey, ChildBfield.EntityChild.NegativeJoinSequence);
            object value;
            if (Method == AggregateMethod.Fetch)
            {
                // 取值
                Edata childData = Fetch(runningContext, childDataList);
                value = childData == null ? null : ChildBentityBfield.GetValue(childData);
            }
            else
            {
                // 其它规约
                value = EdataAggregate.Calculate(childDataList, Method, true, ChildEntityFields);
            }
            bfield.SetValue(data, value);
            runningContext.GetDataIsland().Set(data.DataKey, data.Diff());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="children"></param>
        /// <returns></returns>
        private Edata Fetch(IRunningContext runningContext, ICollection<Edata> children)
        {
            if (children.Count == 0)
            {
                return null;
            }


            Entity entity = children.First().Entity;
            if (Expression.IsNullOrEmpty(ChildFilterCondition))
            {
                if (ChildOrders == null || ChildOrders.Count == 0)
                {
                    return children.First();
                }
                else
                {
                    // 先排序
                    EdataSorte sorte = new EdataSorte(runningContext, entity, ChildOrders);
                    List<Edata> sorting = new List<Edata>(children);
                    sorting.Sort(sorte.Compare);
                    return sorting[0];
                }
            }

            List<Edata> filtered = new List<Edata>(children.Count);
            ExpressionResource expressionResource = new ExpressionResource(entity.ExpressionResource);
            expressionResource.Providers.Add(new IdentityExpressionResourceProvider().Initialize(runningContext));
            ExpressionContext expressionContext = new ExpressionContext(null, expressionResource);
            foreach (Edata child in children)
            {
                expressionContext.VariableSources.Set(entity.SourcePrefix, child);
                if (ChildFilterCondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    filtered.Add(child);
                }
            }

            return filtered.FirstOrDefault();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => Method == AggregateMethod.None || string.IsNullOrEmpty(ChildBfieldName);
        }
    }
}
