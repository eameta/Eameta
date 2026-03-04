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
            hash = HashUtil.Compute(builder.ToString(), HashType.Sha1, BinaryFormatType.ZBase32);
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