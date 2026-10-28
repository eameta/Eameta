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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Meta;
using Ea.Operational;
using Ea.Xml;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof (Operation))]
    public abstract class OperationResponderExtension : WebFormResponderExtension, IOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        protected OperationResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="moldType"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        protected OperationResponderExtension(Kernel kernel, Type moldType, Operation operation, Comb responderId)
            : base(kernel, moldType, responderId)
        {
            ResponderId = Comb.NewComb();
            Operation = operation;
            OperationId = operation.Id;
        }

        /// <summary>
        /// 对应操作标识
        /// </summary>
        public virtual Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Operation Operation
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool CheckImpl(IRunningContext runningContext, Principal principal, bool silence)
        {
            return base.CheckImpl(runningContext, principal, silence) && Operation.Check(runningContext, principal, silence);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            Operation = GetOperation(runningContext);
            base.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual Operation GetOperation(IRunningContext runningContext)
        {
            return runningContext.Service<IOperationService>().Get(OperationId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Module GetDefaultModule(IRunningContext runningContext)
        {
            return Operation.Module;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="models"></param>
        protected override void InnerRegisterMetaModel(IRunningContext runningContext, ICollection<IMetaModel> models)
        {
            base.InnerRegisterMetaModel(runningContext, models);
            models.Add(Operation);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            if(MetaUtil.IsSameKey(targetModel, Operation))
            {
                return (MetaModelDependentLevel.Strong, this);
            }
            return (MaxDependentLevel(level, MetaUtil.IsSameKey(targetModel, Module) ? MetaModelDependentLevel.Breakable : MetaModelDependentLevel.None), this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            base.OnSetting(runningContext);
            ArgumentValidation.CheckEmpty(nameof(OperationId), OperationId);
            runningContext.Service<IOperationService>().Get(OperationId);
        }
    }
}