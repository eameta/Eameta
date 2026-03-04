using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Ea.Json;

namespace Ea.Web.Script
{
    /// <summary>
    /// Javascript脚本多语言常量接口
    /// </summary>
    public interface IJavascriptLangProvider: IJavascriptNamedObjectProvider
    {
        /// <summary>
        /// 创建常量内容项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        JsonDictionary Create(IRunningContext runningContext, CultureInfo culture);
    }
}
