using Ea.Authorization;
using System;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 对于异常的响应处理应实现的接口
    /// </summary>
    public interface IExceptionResponseHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="response"></param>
        /// <param name="mold"></param>
        /// <param name="ex"></param>
        void Process(HttpResponse response, ResponderMold mold, Exception ex);
    }
}
