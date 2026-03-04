using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using Ea.Security;
using Ea.Service;

namespace Ea.Web.Css
{
    /// <summary>
    /// 枚举样式管理器（区别于<see cref="EnumCssNameHelper"/>只管理资源，可以同时管理资源和元数据）
    /// </summary>
    public sealed class EnumCssNameManager
    {
        private readonly string content;
        private readonly string hash;
        private readonly string log;
        private readonly ConcurrentDictionary<string, string> resolveds;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal EnumCssNameManager(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            StringBuilder logger = new StringBuilder();
            Kernel kernel = runningContext.Kernel;
            foreach (EnumCssName cssName in EnumCssName.GetHelper(kernel).GetAll())
            {
                if (cssName.Id == Comb.Empty)
                {
                    continue;
                }

                string cssContent;
                try
                {
                    cssContent = cssName.Read(runningContext, true);
                }
                catch (Exception ex)
                {
                    cssContent = cssName.ReadResource(true);
                    logger.AppendLine(EaException.MessageAndStack(ex));
                }
                if (kernel.Properties.ConfigurationSection.Debug)
                {
                    builder.AppendLine()
                        .AppendLine(String.Format("/* {0}.{1} */", cssName.GroupType, cssName.ValueOrName));
                }
                builder.Append(cssContent);
            }

            content = builder.ToString();
            hash = HashUtil.Compute(content, HashType.Sha1, BinaryFormatType.ZBase32);
            log = logger.ToString();
            resolveds = new ConcurrentDictionary<string, string>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public string GetContent(IRunningContext runningContext, HttpRequest httpRequest)
        {
            return resolveds.GetOrAdd(httpRequest.PathBase, (_) => CssParser.InternalProcessUrl(runningContext, httpRequest, content));
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Log
        {
            get { return log; }
        }
    }
}