using Ea.Web.Responsive;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractResponderProvider : IResponderProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        bool IResponderProvider.IsMatch(IRunningContext runningContext, ResponderMold mold)
        {
            return IsMatch(runningContext, mold);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        protected virtual bool IsMatch(IRunningContext runningContext, ResponderMold mold)
        {
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        bool IResponderProvider.IsMatch(IRunningContext runningContext, Responder responder, string arg)
        {
            return IsMatch(runningContext, responder, arg);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        protected virtual bool IsMatch(IRunningContext runningContext, Responder responder, string arg)
        {
            return true;
        }
    }
}
