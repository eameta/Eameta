using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Net
{
    /// <summary>
    /// 请求内容类型
    /// </summary>
    public enum WebRequestContentType
    {
        /// <summary>
        /// application/x-www-form-urlencoded
        /// </summary>
        FormUrlEncode,
        /// <summary>
        /// multipart/form-data
        /// </summary>
        MultipartFormData,
        /// <summary>
        /// application/json
        /// </summary>
        Json,
        /// <summary>
        /// text/xml
        /// </summary>
        Xml,
        /// <summary>
        /// 无
        /// </summary>
        None
    }
}
