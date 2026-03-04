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
    [GuidAttribute("f1d67403-9dfd-4d00-96ab-2d63601535d5")] //0374d6f1fd9d004d96ab2d63601535d5
    sealed class GetEnumCss: AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            EnumCssNameManager manager = RunningContext.Service<ICssService>().EnumCssNames;

            string hash = manager.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            await ReturnCss(manager.GetContent(RunningContext, Request));
        }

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
            EnumCssNameManager manager = runningContext.Service<ICssService>().EnumCssNames;

            writer.RenderLinkStyleSheet(UrlBuilder.Create<GetEnumCss>(kernel).Add(manager.Hash, null).ToAbsoluteUrl(runningContext, httpRequest));
            writer.WriteLine();

            if (!string.IsNullOrEmpty(manager.Log))
            {
                writer.WriteComment(manager.Log);
            }
        }
    }
}
