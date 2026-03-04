using System;
using System.Collections.Generic;
using System.Text;
using Ea.Json;
using Ea.Web.Script;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    sealed class AuthenticationJsConstProvider : AbstractJavascriptNameObjectProvider, IJavascriptAddinConstantProvider
    {
        /// <summary>
        /// 
        /// </summary>
        public override string[] Names
        {
            get { return new string[] { "Authentication" }; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public JsonDictionary Create(IRunningContext runningContext, HttpRequest httpRequest)
        {
            Kernel kernel = runningContext.Kernel;
            JsonDictionary dictionary = new JsonDictionary();

            dictionary.Add("loginUrl", UrlBuilder.Create<Login>(kernel).ToAbsoluteUrl(runningContext, httpRequest));
            dictionary.Add("logoutUrl", UrlBuilder.Create<Logout>(kernel).ToAbsoluteUrl(runningContext, httpRequest));

            return dictionary;
        }
    }
}
