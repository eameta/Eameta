using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractExpressionDisplayTextPlainAdapter<T>: IExpressionDisplayTextPlainAdapter where T: ExpressionDisplayText
    {
        /// <summary>
        /// 显示文本类型
        /// </summary>
        public Type Type
        {
            get { return typeof(T); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        void IExpressionDisplayTextPlainAdapter.Write(IRunningContext runningContext, ExpressionResource resource, ExpressionDisplayText displayText, StringBuilder writer)
        {
            Write(runningContext, resource, (T)displayText, writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected abstract void Write(IRunningContext runningContext, ExpressionResource resource, T displayText, StringBuilder writer);
    }
}
