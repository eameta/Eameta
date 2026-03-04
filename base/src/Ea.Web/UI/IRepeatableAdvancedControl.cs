using System;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
public interface IRepeatableAdvancedControl
{
    /// <summary>
    /// 设置前后动作
    /// </summary>
    /// <param name="beforeHandler"></param>
    /// <param name="afterHandler"></param>
    void SetBeforeAfterAction(Action<IRunningContext, ControlCollection> beforeHandler, Action<IRunningContext, ControlCollection> afterHandler);
}
