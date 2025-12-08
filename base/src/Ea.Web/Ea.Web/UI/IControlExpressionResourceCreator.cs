using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件表达式资源创建接口
    /// </summary>
    public interface IControlExpressionResourceCreator
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        ExpressionResource Create(IRunningContext runningContext, Control control);
    }
}
