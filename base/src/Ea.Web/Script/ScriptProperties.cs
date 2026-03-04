using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Web.Script
{
    /// <summary>
    /// 脚本配置
    /// </summary>
    public sealed class ScriptProperties
    {
                /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        public ScriptProperties(XmlNode root)
        {
            ArgumentValidation.CheckNull("root", root);
        }
    }
}
