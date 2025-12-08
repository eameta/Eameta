using System;
using Ea.Expressive;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractControlExpressionResourceCreator<T> : IControlExpressionResourceCreator
        where T: Control
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        ExpressionResource IControlExpressionResourceCreator.Create(IRunningContext runningContext, Control control)
        {
            return Create(runningContext, (T) control);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        protected abstract ExpressionResource Create(IRunningContext runningContext, T control);
    }
}