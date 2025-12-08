using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public interface IRepeatableControl
    {
        /// <summary>
        /// 是否是重复式控件（有些控件可以在重复式和普通控件之间切换）
        /// </summary>
        bool IsRepeatableControl { get; }

        /// <summary>
        /// 注册克隆代理，可能存在多个重复式容器，所以需要指定属性名称
        /// </summary>
        /// <param name="propertyName">属性名</param>
        /// <param name="handler"></param>
        void RegisterCloningHandler(string propertyName, Action<IRunningContext, ControlCollection, int> handler);

        /// <summary>
        /// 将当前控件的克隆代理复制给目标控件
        /// </summary>
        /// <param name="target"></param>
        void SetCloningHandlers(IRepeatableControl target);
    }
}
