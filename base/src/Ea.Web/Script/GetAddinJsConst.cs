using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("a3d77403-f437-4a06-b7d9-40f22a785473")] //0374d7a337f4064ab7d940f22a785473
    internal sealed class GetAddinJsConst : AbstractAsyncHttpHandler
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
            IJavascriptAddinConstantService service = runningContext.Service<IJavascriptAddinConstantService>();
            if (!string.IsNullOrEmpty(service.Error))
            {
                errorBuilder.AppendLine(service.Error);
            }
            return new UrlBuilder(Responsive.Responder.Get<GetAddinJsConst>(runningContext))
                .Add(service.Hash, null)
                .ToAbsoluteUrl(runningContext, httpRequest);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            IJavascriptAddinConstantService service = Service<IJavascriptAddinConstantService>();

            string hash = service.Hash;
            if (EnableETag(hash))
            {
                return;
            }

            await ReturnJavascript(service.GetContent(RunningContext, Request));
        }
    }
}