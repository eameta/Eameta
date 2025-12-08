using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 页面格式接口
    /// </summary>
    public interface IPageFormat
    {
        /// <summary>
        /// DOCTYPE
        /// </summary>
        string DocType
        {
            get;
        }

        /// <summary>
        /// 获取内嵌样式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageStyle"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        string GetInbuiltStyle(IRunningContext runningContext, PageStyle pageStyle, Responder responder);

        /// <summary>
        /// Html结尾
        /// </summary>
        string HtmlEnd
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        string Meta
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="main"></param>
        /// <param name="pageStyle"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        void ProcessMain(IRunningContext runningContext, PageMain main, PageStyle pageStyle, Responder responder);

        /// <summary>
        /// body结尾
        /// </summary>
        string BodyEnd
        {
            get;
        }
    }
}
