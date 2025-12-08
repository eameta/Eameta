using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Web.Script;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentitiesJsConstProvider : AbstractJavascriptNameObjectProvider, IJavascriptMetaConstantProvider
    {
        /// <summary>
        /// 
        /// </summary>
        public override string[] Names
        {
            get { return new string[] { "Data", "Bentities" }; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override Type[] ServiceTypes
        {
            get { return new Type[] { typeof(IBentityService) }; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetHash(IRunningContext runningContext)
        {
            return runningContext.Service<IBentityService>().Configurator.Hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public JsonDictionary Create(IRunningContext runningContext, HttpRequest httpRequest)
        {
            JsonDictionary dictionary = new JsonDictionary();
            foreach(Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                dictionary.Add(Plain.Serialize(bentity.Entity.Sn), BentityJavascript.Build(runningContext, bentity));
            }
            return dictionary;
        }
    }
}
