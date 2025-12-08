using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 多响应者特征（标明响应者模版可以生成多个响应者）
    /// </summary>
    [AttributeUsage( AttributeTargets.Class, AllowMultiple = false, Inherited = false )]
    public sealed class MultipleResponderAttribute: Attribute
    {
        private Type processorType;

        /// <summary>
        /// 
        /// </summary>
        public Type ProcessorType
        {
            get { return processorType; }
            set { processorType = value; }
        }
    }
}
