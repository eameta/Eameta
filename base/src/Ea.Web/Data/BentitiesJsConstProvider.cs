// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
