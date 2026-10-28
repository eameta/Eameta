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

using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Island;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;
using Markdig.Syntax;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [UsualMetaModel]
    [GuidAttribute("9dd77403-024e-49ba-9517-a23d3f1c209b")] //0374d79d4e02ba499517a23d3f1c209b
    public sealed class EdataAddingAction : AbstractEdataAction, IMetaModelEasyExpressionResource
    {
        private EdataAddingActionFilling filling;

        private string targetSourcePrefix;
        private Bentity targetBentity;

        /// <summary>
        /// 
        /// </summary>
        public string TargetEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 主键表达式
        /// </summary>
        public Expression IdExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EdataAddingActionFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override Bentity TargetBentity
        {
            get { return targetBentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string TargetSourcePrefix
        {
            get { return targetSourcePrefix ??= TargetDataItemResource.GlobalName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);
            targetBentity = runningContext.Service<IBentityService>().Get(TargetEntityName);
            if (Filling != null)
            {
                Filling.EnsureInitialized(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata target;
            if (!Expression.IsNullOrEmpty(IdExpression))
            {
                Comb id = IdExpression.Evaluate<Comb>(runningContext, expressionContext);
                target = TargetBentity.CreateNew(runningContext, id, true);
            }
            else
            {
                target = TargetBentity.CreateNew(runningContext, true);
            }

            if (Filling != null)
            {
                expressionContext = new ExpressionContext(expressionContext, ExpressionResource);
                expressionContext.VariableSources.Set(TargetDataItemResource.GlobalName, target);
                Filling.Fill(runningContext, expressionContext);
            }
            EdataAddCommand.Execute(runningContext, target);
            ExecuteChildrenImpl(runningContext, expressionContext);
        }

        #region IMetaModelEasyExpressionResource 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string globalName, out DataItemResource value)
        {
            return TargetDataItemResource.IsEquals(globalName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
        {
            return TargetDataItemResource.CreateEnumerator();
        }

        #endregion

        #region 分析模型的依赖情况

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            var (level2, model2) = ((ISecondaryMetaModel)Filling).ParseDependant(runningContext, targetModel);
            if (level2 == MetaModelDependentLevel.Strong)
            {
                return (level2, model2);
            }

            return Max((level, model), (level2, model2));
        }

        #endregion
    }
}
