using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DynamicTextPlainSegment : DynamicTextSegment
    {
        private readonly string value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public DynamicTextPlainSegment(string value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="writer"></param>
        protected override void Evaluate(IRunningContext runningContext, ExpressionContext expressionContext, StreamWriter writer)
        {
            writer.Write(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return value;
        }
    }
}
