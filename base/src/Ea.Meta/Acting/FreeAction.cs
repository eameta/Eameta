using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [UsualMetaModel]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("e4e87d03-04a3-4613-9d09-4b9f53f681a1")] //037de8e4a30413469d094b9f53f681a1
    public sealed class FreeAction : Action
    {
        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            // 本身动作为空，主要意义是执行后面的子动作集
            ExecuteChildrenImpl(runningContext, expressionContext);
        }
    }
}