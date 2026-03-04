using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Operational;
using Ea.Web.Mold;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Operational
{
    /// <summary>
    /// 操作链接基类
    /// </summary>
    public abstract class OperationHyperlink : AbstractHtmlA, IOperationControl
    {
        private Operation operation;

        /// <summary>
        /// 
        /// </summary>
        public OperationHyperlink()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected OperationHyperlink(DataResourceCreatingType dataResourceCreatingType) : base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public OperationHyperlink SetOperation(Comb value)
        {
            OperationId = value;
            return this;
        }

        /// <summary>
        /// 操作
        /// </summary>
        protected Operation Operation
        {
            get { return operation ??= Service<IOperationService>().Get(OperationId); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            operation = runningContext.Service<IOperationService>().Get(OperationId);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            if (!Visible)
            {
                return;
            }

            Visible = Operation.Check(RunningContext, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            if (!OperationId.IsEmpty)
            {
                SetContent(new EnumText(UsualText.Button));
            }
        }
    }
}