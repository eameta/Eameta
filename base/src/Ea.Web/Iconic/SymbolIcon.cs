using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 简单型Svg图标
    /// </summary>
    public sealed class SymbolIcon: Icon
    {
        private readonly SymbolIconKey key;
        private readonly string content;

        /// <summary>
        /// 简单型Svg图标
        /// </summary>
        /// <param name="key"></param>
        /// <param name="content"></param>
        public SymbolIcon(SymbolIconKey key, string content)
        {
            this.key = key;
            this.content = content;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IconKey Key
        {
            get { return key; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Content
        {
            get { return content; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetHtml()
        {
            return Content;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDisplayName(IRunningContext runningContext)
        {
            return key.ToString();
        }
    }
}
