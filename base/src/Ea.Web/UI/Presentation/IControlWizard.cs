using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 控件变化器应实现的接口
    /// </summary>
    public interface IControlWizard
    {
        /// <summary>
        /// 支持的控件类型
        /// </summary>
        Type[] ControlTypes { get; }

        /// <summary>
        /// 控件是否匹配
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetControl"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, Control targetControl);

        /// <summary>
        /// 高级设置页面类型
        /// </summary>
        Type AdvancePage { get; }

        /// <summary>
        /// 执行变化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetControl"></param>
        void Execute(IRunningContext runningContext, Control targetControl);
    }
}
