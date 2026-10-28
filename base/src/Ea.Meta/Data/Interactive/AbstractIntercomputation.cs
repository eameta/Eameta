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
using Ea.Data.Expressive;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Interactive

{
    /// <summary>
    /// 表交互计算基类
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    public abstract class AbstractIntercomputation : PrimaryMetaModel, ICombIdentified, IMetaModelEasyExpressionResource
    {
        /// <summary>
        /// 
        /// </summary>
        public const string DIR_HOST = "Host";

        private Comb id;
        private string entityName;
        private Expression precondition;

        private Bentity bentity;
        private DataItemResourceMap dataItemResources;
        private JoinFieldBits dependentFields;
        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractIntercomputation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        protected AbstractIntercomputation(Bentity bentity)
        {
            EntityName = bentity.EntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get
            {
                if (id == Comb.Empty)
                {
                    id = Comb.NewComb();
                }
                return id;
            }
            set { id = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string HostSourcePrefix
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected DataItemResourceMap DataItemResources
        {
            get { return dataItemResources; }
        }

        /// <summary>
        /// 实体表名称
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
            set { entityName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get { return bentity; }
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get { return precondition; }
            set { precondition = value; }
        }

        /// <summary>
        /// 依赖字段范围
        /// </summary>
        [XmlIgnore]
        public JoinFieldBits DependentFields
        {
            get { return dependentFields; }
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract IEnumerable<EntityField> AffectedFields
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource;

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            bentity = runningContext.Service<IBentityService>().Get(EntityName);

            expressionResource = ExpressionResource.Create(runningContext);
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
            dataItemResources = new();
            DataItemResource hostDataItemResource = DataItemResource.Create<Edata>(false, Id, DIR_HOST, DIR_HOST)
                .AddSpecs(bentity.ToSpecs())
                .AddDisplayName(delegate { return Resources.TypeRes_Ea_Data_Interactive_AbstractBentityIntercomputation_CurrentSourcePrefix; });
            HostSourcePrefix = hostDataItemResource.GlobalName;
            dataItemResources.Add(hostDataItemResource);

            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            dependentFields = new JoinFieldBits(bentity.Entity);
            if (Precondition != null)
            {
                dependentFields.Merge(EntityVariable.GetFieldBits(entityConfigurator, ExpressionResource, hostDataItemResource.GlobalName, Precondition));
            }
        }

        #endregion

        #region 执行交互运算

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host"></param>
        /// <param name="updatedFields"></param>
        /// <param name="fillingSettings"></param>
        public void Execute(IRunningContext runningContext, Edata host, EntityFieldBits updatedFields, FillingSettings fillingSettings)
        {
            if (!EvaluatePrecondition(runningContext, host))
            {
                return;
            }

            ExecuteImpl(runningContext, host, updatedFields, fillingSettings);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host"></param>
        /// <param name="updatedFields"></param>
        protected abstract void ExecuteImpl(IRunningContext runningContext, Edata host, EntityFieldBits updatedFields, FillingSettings fillingSettings);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host"></param>
        /// <returns></returns>
        private bool EvaluatePrecondition(IRunningContext runningContext, Edata host)
        {
            if (Precondition == null)
            {
                return true;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(HostSourcePrefix, host);
            return Precondition.Evaluate<bool>(runningContext, expressionContext);
        }

        #endregion

        #region IMetaModelEasyExpressionResource 方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string globalName, out DataItemResource value)
        {
            return dataItemResources.TryGetValue(globalName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
        {
            return dataItemResources.GetEnumerator();
        }

        #endregion

        /// <summary>
        /// 创建用于先决条件的表达式资源
        /// </summary>
        /// <param name="runningContext"></param>s
        /// <returns></returns>
        public ExpressionResource CreateExpressionResource4Precondition(IRunningContext runningContext)
        {
            ExpressionResource expressionResource = new ExpressionResource(ExpressionResource.Create(runningContext, true));
            Bentity bentity = runningContext.Service<IBentityService>().Get(EntityName);
            VariableExpressionResourceProvider verp = new VariableExpressionResourceProvider(Id, DIR_HOST, bentity, DIR_HOST);
            expressionResource.Providers.Add(verp);
            return expressionResource;
        }
    }
}
