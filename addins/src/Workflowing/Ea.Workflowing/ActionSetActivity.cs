using System;
using System.Runtime.InteropServices;
using Ea.Acting;
using Ea.Expressive;
using Ea.Workflowing.Runtime;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 动作集活动
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("dbd57403-0faa-4cdb-8896-8f7beac729fa")] //0374d5dbaa0fdb4c88968f7beac729fa
    public sealed class ActionSetActivity: AbstractAutomaticActivity
    {
        private ActionSet actionSet;

        /// <summary>
        /// 动作集活动
        /// </summary>
        public ActionSetActivity() 
        {
        }

        /// <summary>
        /// 动作集活动
        /// </summary>
        /// <param name="id"></param>
        public ActionSetActivity(Comb id)
        {
            Id = id;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ActivityType Type => ActivityType.ActionSet;

        /// <summary>
        /// 动作集
        /// </summary>
        public ActionSet ActionSet
        {
            get => actionSet ?? SetActionSet(new ActionSet());
            set => SetActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ActionSetActivity.ActionSet);
            }
            actionSet = value;
            return actionSet;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating"></param>
        protected override void OnExecute(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            ActionSet.Execute(runningContext, workflowRunner.ExpressionContext);
        }
    }
}