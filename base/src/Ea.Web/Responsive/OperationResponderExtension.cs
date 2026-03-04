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
        protected override MetaModelDependentLevel ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            MetaModelDependentLevel level = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return level;
            }

            if(MetaUtil.IsSameKey(targetModel, Operation))
            {
                return MetaModelDependentLevel.Strong;
            }
            return MaxDependentLevel(level, MetaUtil.IsSameKey(targetModel, Module) ? MetaModelDependentLevel.Breakable : MetaModelDependentLevel.None);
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