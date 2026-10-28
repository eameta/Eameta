// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
        /// <param name="root"></param>
        /// <param name="main"></param>
        /// <param name="pageStyle"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        void ProcessMain(IRunningContext runningContext, PageRoot root, PageMain main, PageStyle pageStyle, Responder responder);

        /// <summary>
        /// body结尾
        /// </summary>
        string BodyEnd
        {
            get;
        }
    }
}
