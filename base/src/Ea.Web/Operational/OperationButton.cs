using Ea.Data;
using Ea.Globalization;
using Ea.Operational;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Operational
{
    /// <summary>
    /// 操作按钮基类
    /// </summary>
    public abstract class OperationButton<T>: ActButton, IOperationControl where T: Operation
    {
        private T operation;

        /// <summary>
        /// 
        /// </summary>
        public OperationButton()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected OperationButton(DataResourceCreatingType dataResourceCreatingType) : base(dataResourceCreatingType)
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
        public ActButton SetOperationId(Comb value)
        {
            OperationId = value;
            return this;
        }

        /// <summary>
        /// 操作
        /// </summary>
        protected virtual T Operation
        {
            get { return operation ??= Service<IOperationService>().Get<T>(OperationId); }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!Visible)
            {
                return;
            }

            Visible = Operation.Check(RunningContext, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetTranscatComment()
        {
            return $"执行{GetString(GetType())}提交：{Operation.FullDisplayName.Get(RunningContext)}。";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            // 这个能否直接引用
            SetContent(new PlainText(runningContext.Service<IOperationService>().Get<T>(OperationId).DisplayName.Get(runningContext)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            operation = runningContext.Service<IOperationService>().Get<T>(OperationId);
        }
    }
}
