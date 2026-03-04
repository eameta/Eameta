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
    /// 纯文本节点
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("55fa7d03-6696-4335-ae3a-da0d74e03ea4")] //037dfa5596663543ae3ada0d74e03ea4
    public sealed class TextBuildingPlainNode: TextBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string Text
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            string result = $"{Prefix}{Text}{Suffix}";
            return string.IsNullOrEmpty(result) ? runningContext.GetString(UsualText.EmptyValue) : result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        protected override void DryRunItSelf(IRunningContext runningContext, StringBuilder builder)
        {
            builder.Append(Text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override string EvaluateItSelf(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return Text;
        }
    }
}
