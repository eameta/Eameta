using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 默认应用框架，所有未特殊声明所属应用框架的页面都属于默认应用框架
    /// </summary>
    public sealed class DefaultApplicationFramework: IApplicationFramework
    {
        private static readonly Comb id = Plain.DeserializeComb("0374d6b2f35a3848850891ac655d1819");

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }
    }
}
