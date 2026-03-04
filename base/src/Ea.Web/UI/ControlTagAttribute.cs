using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件标签（用于控件分类）
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class ControlTagAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        public ControlTagAttribute(ControlTag tag)
        {
            Tag = tag;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="subtag"></param>
        public ControlTagAttribute(ControlTag tag, string subtag)
        {
            Tag = tag;
            Subtag = subtag;
        }

        /// <summary>
        /// 标准名
        /// </summary>
        public ControlTag Tag
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Subtag
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return StringPool.Intern(string.IsNullOrEmpty(Subtag) ? Tag.ToString() : $"{Tag}.{Subtag}");
        }
    }
}
