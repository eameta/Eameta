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

using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Ea.Security;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class GlobalScript
    {
        private readonly string hash;
        readonly ScriptResourceManager scriptResourceManager;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scriptResourceManager"></param>
        internal GlobalScript(IRunningContext runningContext, ScriptResourceManager scriptResourceManager)
        {
            this.scriptResourceManager = scriptResourceManager;

            JavascriptBuilder builder = new JavascriptBuilder();
            scriptResourceManager.Write(runningContext, builder);
            hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, builder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        public string GetContent(IRunningContext runningContext, HttpRequest httpRequest)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(httpRequest), httpRequest);
            JavascriptBuilder builder = new JavascriptBuilder();
            scriptResourceManager.Write(runningContext, builder);
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }
    }
}