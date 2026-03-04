using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Ea.Web.Css
{
    /// <summary>
    /// Css分析器
    /// </summary>
    public static class CssParser
    {
        internal static readonly Regex RegexUrl = new Regex(@"url[ ]*\([ ]*(?<url>[^""'][^\)]+[^""']|""[^""]+""|'[^']+')[ ]*\)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="css"></param>
        /// <returns></returns>
        internal static string InternalProcessUrl(IRunningContext runningContext, HttpRequest httpRequest, string css)
        {
            Debug.Assert(runningContext != null);
            if(String.IsNullOrEmpty(css))
            {
                return css;
            }

            return RegexUrl.Replace(css, delegate(Match match) { return Replace(runningContext, httpRequest, match); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="match"></param>
        /// <returns></returns>
        private static string Replace(IRunningContext runningContext, HttpRequest httpRequest, Match match)
        {
            string url = match.Groups["url"].Value;
            url = url.Trim();

            // 双引号
            bool doubleQuoted = url.StartsWith("\"") && url.EndsWith("\"");
            if (doubleQuoted)
            {
                url = url.Substring(1, url.Length - 2);
                return String.Concat("url(\"", httpRequest.ResolveUrl(runningContext, url), "\")");
            }

            // 单引号
            bool quoted = url.StartsWith("'") && url.EndsWith("'");
            if (quoted)
            {
                url = url.Substring(1, url.Length - 2);
                return String.Concat("url('", httpRequest.ResolveUrl(runningContext, url), "')");
            }

            return String.Concat("url(", httpRequest.ResolveUrl(runningContext, url), ")");
        }
    }
}
