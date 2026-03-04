using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("f2d67403-86de-4b0c-b310-b2bd850bacf8")] //0374d6f2de860c4bb310b2bd850bacf8
    sealed class GetNecessaryCss: AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="writer"></param>
        public static void Write(IRunningContext runningContext, HttpRequest httpRequest, HtmlWriter writer)
        {
            ArgumentValidation.CheckNull(nameof(writer), writer);

            Kernel kernel = runningContext.Kernel;
            NecessaryCss necessaryCss = MetaUtil.GetSingleton<NecessaryCss>(runningContext);
            if (!string.IsNullOrEmpty(necessaryCss.Content))
            {
                writer.RenderLinkStyleSheet(UrlBuilder.Create<GetNecessaryCss>(kernel).Add(necessaryCss.Hash, null).ToAbsoluteUrl(runningContext, httpRequest));
                writer.WriteLine();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            NecessaryCss necessaryCss = MetaUtil.GetSingleton<NecessaryCss>(RunningContext);

            string hash = necessaryCss.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            await ReturnCss(necessaryCss.Content);
        }
    }
}
