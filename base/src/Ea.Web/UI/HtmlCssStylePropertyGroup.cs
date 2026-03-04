using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("add77403-9001-4aea-b48a-b802ef520b90")] //0374d7ad0190ea4ab48ab802ef520b90
    public sealed class HtmlCssStylePropertyGroup
    {
        private string displayName;
        private Expression condition;

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 显示名
        /// </summary>
        public string DisplayName
        {
            get { return displayName; }
            set { displayName = value; }
        }

        /// <summary>
        /// 条件
        /// </summary>
        public Expression Condition
        {
            get { return condition; }
            set { condition = value; }
        }
    }
}
