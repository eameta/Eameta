using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IResponderCacheService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        Responder GetSingle(IRunningContext runningContext, Comb id, Func<IRunningContext, Responder> handler);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="handler"></param>
        /// <param name="processor"></param>
        /// <returns></returns>
        Dictionary<Comb, Responder> GetMultiple(IRunningContext runningContext, Comb id, Func<IRunningContext, Dictionary<Comb, Responder>> handler, IMultipleResponderProcessor processor);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="handler"></param>
        /// <param name="processor"></param>
        /// <returns></returns>
        Dictionary<string, object> GetMultipleItems(IRunningContext runningContext, Comb id, Func<IRunningContext, Dictionary<Comb, Responder>> handler, IMultipleResponderProcessor processor);
    }
}
