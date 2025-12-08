using Ea.Data;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 表达式节点
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3efe7d03-0f02-47af-9696-fbd8c16abbd1")] //037dfe3e020faf479696fbd8c16abbd1
    public sealed class TextBuildingExpressionNode: TextBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        protected override void DryRunItSelf(IRunningContext runningContext, StringBuilder builder)
        {
            ExpressionResource expressionResource = ExpressionResource;
            builder.Append(Expression?.GetDisplayPlain(runningContext, expressionResource));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            ExpressionResource expressionResource = ExpressionResource;
            return $"{Prefix}{Expression?.GetDisplayPlain(runningContext, expressionResource)}{Suffix}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override string EvaluateItSelf(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            object result = Expression.Evaluate<object>(runningContext, expressionContext);
            return runningContext.Kernel.Plain.Serialize(result);
        }
    }
}
