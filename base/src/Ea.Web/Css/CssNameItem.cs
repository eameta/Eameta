using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class CssNameItem
    {
        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 获取设计提示
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public abstract string GetDesignPrompt(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        internal abstract string Execute(IRunningContext runningContext, Control control);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override sealed bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (obj.GetType() != GetType())
            {
                return false;
            }

            CssNameItem cssNameItem = (CssNameItem)obj;

            return Equals(Precondition, cssNameItem.Precondition) && EqualsMore(cssNameItem);
        }

        /// <summary>
        /// 比较细节
        /// </summary>
        /// <param name="cssNameItem"></param>
        /// <returns></returns>
        protected abstract bool EqualsMore(CssNameItem cssNameItem);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override sealed int GetHashCode()
        {
            if (Precondition == null)
            {
                return GetMoreHashCode();
            }
            else
            {
                return HashCode.Combine(Precondition.GetHashCode(), GetMoreHashCode());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract int GetMoreHashCode();
    }
}
