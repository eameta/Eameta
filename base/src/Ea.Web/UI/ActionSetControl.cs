using System;
using System.Runtime.InteropServices;
using Ea.Acting;
using Ea.Data;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 动作集控件，可见时执行动作集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("cf1f8903-9f48-4298-b279-ce68da0db0ab")] //03891fcf489f9842b279ce68da0db0ab
    [ControlTag(ControlTag.Application)]
    public sealed class ActionSetControl : Control
    {
        ActionSet actionSet;

        /// <summary>
        /// 动作集
        /// </summary>
        public ActionSet ActionSet
        {
            get
            {
                return actionSet ??= new ActionSet() { PropertyName = nameof(ActionSet), Parent = this };
            }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                    value.PropertyName = nameof(ActionSet);
                }
                actionSet = value;
            }
        }

        /// <summary>
        /// 启用事务
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool TransactionEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            ExpressionContext expressionContext = CreateExpressionContext();
            // 确保创建数据岛
            RunningContext.EnsureDataIsland();
            if (TransactionEnable)
            {
                // 事务方式
                Transact($"执行{GetString(GetType())}：{GetDesigningDisplayName(RunningContext)}。", trc => ActionSet.Execute(trc, expressionContext));
            }
            else
            {
                ActionSet.Execute(RunningContext, expressionContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            ActionSet.Initialize(runningContext);
        }
    }
}
