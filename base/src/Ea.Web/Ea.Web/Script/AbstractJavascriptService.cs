using System;
using System.Collections.Generic;
using System.Reflection;
using Ea.Data;
using Ea.Json;
using Ea.Logging;
using Ea.Security;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractJavascriptService : AbstractService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="hasher"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected static string Write(Hasher hasher, string text)
        {
            hasher.Write(text);
            return text;
        }
    }
}
