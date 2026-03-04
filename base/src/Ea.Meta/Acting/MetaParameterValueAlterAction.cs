using System;
using System.Runtime.InteropServices;
using Ea.Customization;
using Ea.Expressive;
using Ea.Individual;
using Ea.Properties;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e81c8903-94bd-4772-98c2-dd56327cabc1")] //03891ce8bd94724798c2dd56327cabc1
    public sealed class MetaParameterValueAlterAction : Action
    {
        /// <summary>
        /// 
        /// </summary>
        public Comb ParameterId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractMetaParameter Parameter
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否要清除值
        /// </summary>
        public bool IsClearing
        {
            get;
            set;
        }

        /// <summary>
        /// 参数值
        /// </summary>
        public Expression Value
        {
            get;
            set;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);
            Parameter = runningContext.Service<IMetaParameterService>().Get(ParameterId);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (IsClearing)
            {
                // 清除
                if (Parameter.IsUser)
                {
                    MetaParameterValueIndividuality.Delete(runningContext, Parameter);
                }
                else
                {
                    MetaParameterValueCustom parameterValue = new MetaParameterValueCustom(ParameterId);
                    runningContext.Execute(runningContext.Service<ICustomService>().CreateDeleteCommand(parameterValue));
                }
            }
            else
            {
                object value = Value.Evaluate(runningContext, expressionContext, Parameter.Type);
                if (Parameter.IsUser)
                {
                    MetaParameterValueIndividuality individuality;
                    if (!MetaParameterValueIndividuality.TryGet(runningContext, Parameter, out individuality))
                    {
                        individuality = new MetaParameterValueIndividuality(Parameter);
                    }
                    individuality.SetValue(runningContext.Kernel, Parameter, value);
                    runningContext.Execute(new IndividualitySetCommand(individuality));
                }
                else
                {
                    MetaParameterValueCustom parameterValue;
                    if (!runningContext.Service<ICustomService>().TryGet(runningContext, Parameter.Id.ToString(), out parameterValue))
                    {
                        parameterValue = new MetaParameterValueCustom(Parameter.Id);
                    }
                    parameterValue.TypedValue = value;
                    parameterValue.Value = runningContext.Kernel.Plain.Serialize(parameterValue.TypedValue);
                    runningContext.Execute(runningContext.Service<ICustomService>().CreateSetCommand(parameterValue));
                }
            }

            // 本身动作为空，主要意义是执行后面的子动作集
            ExecuteChildrenImpl(runningContext, expressionContext);
        }
    }
}