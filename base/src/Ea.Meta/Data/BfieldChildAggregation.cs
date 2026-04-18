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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 字段子表聚合
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c6d57403-0279-4835-b462-3b6daa6abeb7")] //0374d5c679023548b4623b6daa6abeb7
    public sealed class BfieldChildAggregation: IXmlIgnoreDynamic
    {
        private AggregateMethod method;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractFieldBfield Parent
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
        /// 聚合方式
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
        public AbstractFieldBfield ChildBentityBfield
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

            if (!string.IsNullOrEmpty(ChildBentityBfieldName))
            {
                // 单个字段的情况
                ChildBentityBfield = ChildBfield.ChildBentity.Get(ChildBentityBfieldName).As<AbstractFieldBfield>();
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
                ChildBentityBfields = new AbstractNativeBfield[0];
                ChildEntityFields = new List<EntityField>();
            }
        }

        /// <summary>
        /// 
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

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => Method == AggregateMethod.None;
        }
    }
}
