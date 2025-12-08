using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 枚举型Svg图标
    /// </summary>
    public sealed class EnumIcon: Icon
    {
        private readonly EnumIconKey key;
        private readonly string content;

        /// <summary>
        /// 内嵌Svg图标
        /// </summary>
        /// <param name="enumValue"></param>
        public EnumIcon(object enumValue)
        {
            key = new EnumIconKey(enumValue);
            Type enumType = enumValue.GetType();
            string resourceName = string.Concat(enumType.FullName, ".", enumValue, ".svg");
            using (Stream stream = enumType.Assembly.GetManifestResourceStream(resourceName))
            {
                if (stream != null)
                {
                    content = new StreamReader(stream).ReadToEnd();
                }
            }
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
            return runningContext.Kernel.Resource.GetString(key.Value) ?? key.Value.ToString();
        }
    }
}
