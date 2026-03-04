using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class AjaxLoginOptions
    {
        private readonly string manager;
        private readonly JavascriptBuilder javacript;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="manager"></param>
        public AjaxLoginOptions(string manager)
        {
            this.manager = manager;
            javacript = new JavascriptBuilder();
        }

        /// <summary>
        /// 管理器名称（客户端变量名）
        /// </summary>
        public string Manager
        {
            get { return manager; }
        }

        /// <summary>
        /// 
        /// </summary>
        public JavascriptBuilder Javascript
        {
            get { return javacript; }
        }
    }
}
