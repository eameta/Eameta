using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI.Designable
{
    /// <summary>
    /// 控件插入选项
    /// </summary>
    public class ControlInsertionOptions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="targetProperty"></param>
        public ControlInsertionOptions(Control target, string targetProperty)
        {
            Target = target;
            TargetProperty = targetProperty;
        }

        /// <summary>
        /// 要插入的目标控件
        /// </summary>
        public Control Target
        {
            get;
        }

        /// <summary>
        /// 要插入的目标控件容器属性名称
        /// </summary>
        public string TargetProperty
        {
            get;
        }
    }
}
