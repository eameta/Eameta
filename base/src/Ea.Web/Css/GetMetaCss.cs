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
    [GuidAttribute("f2d67403-76ab-4983-8d45-35dc2b0ffcee")] //0374d6f2ab7683498d4535dc2b0ffcee
    sealed class GetMetaCss: AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            IMetaCssItemService service = RunningContext.Service<IMetaCssItemService>();

            string hash = service.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            StringBuilder builder = new StringBuilder();
            foreach(MetaCssItem cssItem in service.Items)
            {
                builder.AppendLine(CssParser.InternalProcessUrl(RunningContext, Request, cssItem.Content).Replace("$", cssItem.Name));
            }

            await ReturnCss(builder.ToString());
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
            IMetaCssItemService service = runningContext.Service<IMetaCssItemService>();
            if (!service.IsEmpty)
            {
                writer.RenderLinkStyleSheet(UrlBuilder.Create<GetMetaCss>(kernel).Add(service.Hash, null).ToAbsoluteUrl(runningContext, httpRequest));
                writer.WriteLine();
            }
        }
    }
}
