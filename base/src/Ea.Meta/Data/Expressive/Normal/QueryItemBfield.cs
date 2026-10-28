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
using Ea.Globalization;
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
    [XmlSerializable]
    [GuidAttribute("e1de8003-c4de-44d5-9af5-4273e8bdc062")] //0380dee1dec4d5449af54273e8bdc062
    public sealed class QueryItemBfield: QueryItem
    {
        /// <summary>
        /// 
        /// </summary>
        public QueryItemBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        internal QueryItemBfield(AbstractNativeBfield bfield): base(true)
        {
            Id = bfield.Id;
            BfieldName = bfield.Name;
            Bfield = bfield;
            IsShortcut = bfield.EnableQueryShortcut;
        }

        /// <summary>
        /// 
        /// </summary>
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence JoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractNativeBfield Bfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IList<VariableExpression> Variables
        {
            get;
            private set;
        }

        /// <summary>
        /// 目标表筛选条件（用于引用单表和字典）
        /// </summary>
        public Expression TargetFilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 整数查询类型
        /// </summary>
        [XmlIgnoreValue(IntegerQueryType.Auto)]
        public IntegerQueryType IntegerQueryType
        {
            get;
            set;
        } = IntegerQueryType.Auto;

        /// <summary>
        /// 目标表表达式资源
        /// </summary>
        public ExpressionResource TargetExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 目标表数据项资源
        /// </summary>
        public DataItemResource Target
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{GetDisplayName(runningContext)}({BfieldName})";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Bentity end = Parent.Bentity;
            if (!string.IsNullOrEmpty(JoinPrefix))
            {
                JoinSequence = JoinSequence.Parse(runningContext, Parent.EntityName, JoinPrefix);
                end = runningContext.Service<IBentityService>().Get(JoinSequence.EndEntity.Name);
            }
            Bfield = end.Get(BfieldName).As<AbstractNativeBfield>();

            List<VariableExpression> variables = new List<VariableExpression>();
            foreach(EntityField field in Bfield.EntityFields)
            {
                variables.Add((VariableExpression)field.ToExpression(null, JoinPrefix));
            }
            Variables = variables.AsReadOnly();

            if (Bfield is ISingleCiteBfield singleCiteBfield)
            {
                Bentity targetBentity = singleCiteBfield.TargetBentity;
                Target = DataItemResource.Create<Edata>(false, Id, nameof(Target), string.Empty)
                    .AddSpecs(targetBentity.ToSpecs())
                    .AddDisplayName(new HandlerMultilingualText(rc => rc.Kernel.Resource.GetPropertyString<QueryItemBfield>(nameof(Target))));
                TargetExpressionResource = ExpressionResource.Create(runningContext);
                TargetExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] { nameof(Target) }, null));
                TargetExpressionResource.Queriables.Set(Target.GlobalName);
                TargetExpressionResource.ToReadOnly();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDisplayName(IRunningContext runningContext)
        {
            return Bfield.DisplayName.Get(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            if (!string.IsNullOrEmpty(JoinPrefix))
            {
                builder.Append($"[{JoinPrefix}], ");
            }
            builder.Append(Bfield.Name);
            if (!Expression.IsNullOrEmpty(TargetFilterCondition))
            {
                builder.Append(", ").Append(runningContext.Resource.GetPropertyString<QueryItemBfield>(nameof(TargetFilterCondition)));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnDeleted(IRunningContext runningContext)
        {
            base.OnDeleted(runningContext);
            // 去掉字段上的属性，避免自动生成
            Bfield.EnableQuery = false;
            runningContext.Execute(MetaUtil.CreateSetCommand(Bfield));
        }
    }
}
