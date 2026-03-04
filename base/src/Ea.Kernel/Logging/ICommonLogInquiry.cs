using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Logging
{
    /// <summary>
    /// 日志通用查询接口
    /// </summary>
    public interface ICommonLogInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        SimpleTable List(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, PagingInfo pagingInfo);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        SimpleTableRow Get(IRunningContext runningContext, string backupName, Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="runningNumber"></param>
        /// <param name="nextId"></param>
        /// <returns></returns>
        bool TryGetNext(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, long runningNumber, out Comb nextId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="runningNumber"></param>
        /// <param name="previousId"></param>
        /// <returns></returns>
        bool TryGetPrevious(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, long runningNumber, out Comb previousId);
    }
}
