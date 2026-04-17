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

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractMetaModelExpressionResourceProvider<T> : AbstractExpressionResourceProvider
        where T : IMetaModel
    {
        private MetaModelKey metaModelKey;
        private T metaModel;
        private IVariableSourceResourceProvider variableSources;
        private IParameterResourceProvider parameters;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractMetaModelExpressionResourceProvider()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModel"></param>
        protected AbstractMetaModelExpressionResourceProvider(IRunningContext runningContext, T metaModel): this(runningContext, metaModel, false)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModel"></param>
        /// <param name="delayCreatingProviders"></param>
        protected AbstractMetaModelExpressionResourceProvider(IRunningContext runningContext, T metaModel, bool delayCreatingProviders)
        {
            this.metaModel = metaModel;
            metaModelKey = MetaUtil.BuildKey(metaModel);
            if (!delayCreatingProviders)
            {
                CreateProviders(runningContext);
                SetInitialized();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected void CreateProviders(IRunningContext runningContext)
        {
            variableSources = CreateVariableSource(runningContext, metaModel);
            parameters = CreateParameter(runningContext, metaModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        protected abstract IVariableSourceResourceProvider CreateVariableSource(IRunningContext runningContext, T metaModel);

        /// <summary>
        /// 
        /// </summary>
        public override sealed IVariableSourceResourceProvider VariableSources
        {
            get { return variableSources; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override sealed IParameterResourceProvider Parameters
        {
            get { return parameters; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        protected abstract IParameterResourceProvider CreateParameter(IRunningContext runningContext, T metaModel);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected override void PostDeserialize(Kernel kernel, string[] arguments)
        {
            base.PostDeserialize(kernel, arguments);
            metaModelKey = kernel.Plain.Deserialize<MetaModelKey>(arguments[1]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected override void AppendArguments(Kernel kernel, List<string> arguments)
        {
            base.AppendArguments(kernel, arguments);
            arguments.Add(metaModelKey.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override sealed void InnerInitialize(IRunningContext runningContext)
        {
            base.InnerInitialize(runningContext);
            metaModel = MetaUtil.EnsureGet<T>(runningContext, metaModelKey);
            CreateProviders(runningContext);
        }
    }
}