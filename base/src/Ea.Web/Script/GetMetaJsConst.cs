using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("a3d77403-63f9-4b02-9331-8d5bf0f61b85")] //0374d7a3f963024b93318d5bf0f61b85
    internal sealed class GetMetaJsConst : AbstractAsyncHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="errorBuilder"></param>
        /// <returns></returns>
        internal static string GetUrl(IRunningContext runningContext, HttpRequest httpRequest, StringBuilder errorBuilder)
        {
            IJavascriptMetaConstantService service = runningContext.Service<IJavascriptMetaConstantService>();
            if (!string.IsNullOrEmpty(service.Error))
            {
                errorBuilder.AppendLine(service.Error);
            }
            return new UrlBuilder(Responsive.Responder.Get<GetMetaJsConst>(runningContext))
                .Add(service.Hash, null)
                .ToAbsoluteUrl(runningContext, httpRequest);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            IJavascriptMetaConstantService service = Service<IJavascriptMetaConstantService>();

            string hash = service.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            await ReturnJavascript(service.GetContent(RunningContext, Request));
        }
    }
}