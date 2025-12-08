using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// Javascript多语言服务基类
    /// </summary>
    interface IJavascriptLangService : IService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <returns></returns>
        JavascriptLang GetLang(CultureInfo culture);
    }
}
